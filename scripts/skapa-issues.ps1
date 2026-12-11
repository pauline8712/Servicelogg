# Skapar epics, user stories och missbruksberättelser som issues i pauline8712/Servicelogg,
# kopplar stories som sub-issues till sin epic, lägger allt i GitHub Project #13 och sätter fälten.
# Stänger också de färdiga docs-issues för Del A (#1-#7 och #9).
#
# Kör från repomappen:   powershell -ExecutionPolicy Bypass -File .\scripts\skapa-issues.ps1
# Skriptet går att köra igen. Issues som redan finns känns igen på id:t före kolon (t.ex. "US-2.4").
# För dem uppdateras titel, text och Priority, Size, Typ och Role. Status och Iteration rörs inte,
# så kort som du har flyttat på boarden ligger kvar där de är.

# Continue: Windows PowerShell 5.1 gör annars stderr-utskrifter från gh till fel. Fel fångas via exit-koden.
$ErrorActionPreference = 'Continue'
[Console]::OutputEncoding = [System.Text.Encoding]::UTF8
$OutputEncoding = [System.Text.Encoding]::UTF8

$Owner     = 'pauline8712'
$Repo      = 'pauline8712/Servicelogg'
$ProjectNo = 13
$Milestone = 'Del B – Bygg och leverera'
$DataFile  = Join-Path $PSScriptRoot 'issues.json'
$Utf8NoBom = New-Object System.Text.UTF8Encoding($false)

function Invoke-Gh {
    $errFile = [System.IO.Path]::GetTempFileName()
    $out = & gh.exe @args 2>$errFile
    $code = $LASTEXITCODE
    $err = Get-Content -Raw $errFile -ErrorAction SilentlyContinue
    Remove-Item $errFile -ErrorAction SilentlyContinue
    if ($code -ne 0) { Write-Host "gh $($args -join ' ') misslyckades:`n$err" -ForegroundColor Red; exit 1 }
    return ($out -join "`n")
}

# --- 0. Kontroller -----------------------------------------------------------
Write-Host '== Kontrollerar gh-inloggning' -ForegroundColor Cyan
& gh.exe auth status 2>&1 | Out-Null
if ($LASTEXITCODE -ne 0) { Write-Host 'Du är inte inloggad i gh. Kör: gh auth login' -ForegroundColor Yellow; exit 1 }
$scopes = (& gh.exe auth status 2>&1) -join ' '
if ($scopes -notmatch "'project'") {
    Write-Host 'gh saknar behörigheten project. Kör först:  gh auth refresh -s project' -ForegroundColor Yellow
    exit 1
}
$data = Get-Content -Raw -Encoding UTF8 $DataFile | ConvertFrom-Json

# --- 1. Hämta Project-id, fält och alternativ --------------------------------
Write-Host '== Hämtar fält från Project' -ForegroundColor Cyan
$q = @'
query($login:String!,$num:Int!){ user(login:$login){ projectV2(number:$num){ id
  fields(first:40){ nodes{
    ... on ProjectV2SingleSelectField { id name options { id name } }
    ... on ProjectV2IterationField { id name configuration { iterations { id title } completedIterations { id title } } }
  } } } } }
'@
$fieldsJson = Invoke-Gh api graphql -f query=$q -f login=$Owner -F num=$ProjectNo | ConvertFrom-Json
$proj = $fieldsJson.data.user.projectV2
$ProjectId = $proj.id
$fields = @{}
foreach ($f in $proj.fields.nodes) { if ($f.name) { $fields[$f.name] = $f } }
foreach ($need in 'Status','Priority','Size','Typ','Role','Iteration') {
    if (-not $fields.ContainsKey($need)) { Write-Host "Fältet $need finns inte i Projectet." -ForegroundColor Red; exit 1 }
}
$iterB = @($fields['Iteration'].configuration.iterations) + @($fields['Iteration'].configuration.completedIterations) |
         Where-Object { $_.title -like '*v50*' } | Select-Object -First 1
if (-not $iterB) { Write-Host 'Hittar inte iterationen Del B – v50.' -ForegroundColor Red; exit 1 }

function Set-Select($itemId, $fieldName, $optionName) {
    if (-not $optionName) { return }
    $f = $fields[$fieldName]
    $opt = $f.options | Where-Object { $_.name -eq $optionName } | Select-Object -First 1
    if (-not $opt) { Write-Host "  ! Alternativet '$optionName' finns inte i fältet $fieldName" -ForegroundColor Yellow; return }
    Invoke-Gh project item-edit --id $itemId --project-id $ProjectId --field-id $f.id --single-select-option-id $opt.id | Out-Null
}
function Set-Fields($itemId, $it, $isNew) {
    if ($isNew) { Set-Select $itemId 'Status' 'Backlog' }
    Set-Select $itemId 'Priority' $it.priority
    Set-Select $itemId 'Size'     $it.size
    Set-Select $itemId 'Typ'      $it.typ
    Set-Select $itemId 'Role'     $it.role
    if ($isNew) { Invoke-Gh project item-edit --id $itemId --project-id $ProjectId --field-id $fields['Iteration'].id --iteration-id $iterB.id | Out-Null }
}

# --- 2. Befintliga issues (så att skriptet kan köras igen) -------------------
# Nyckeln är det som står före första kolon i titeln, t.ex. "US-2.4" eller "Epic 7".
function Get-Key($title) { return ($title -split ':')[0].Trim() }
$existing = @{}
(Invoke-Gh issue list --repo $Repo --state all --limit 300 --json 'number,title,url' | ConvertFrom-Json) |
    ForEach-Object { $existing[(Get-Key $_.title)] = $_ }

function Ensure-Issue($it) {
    $key = Get-Key $it.title
    $tmp = [System.IO.Path]::GetTempFileName()
    [System.IO.File]::WriteAllText($tmp, $it.body, $Utf8NoBom)
    if ($existing.ContainsKey($key)) {
        $old = $existing[$key]
        Invoke-Gh issue edit $old.number --repo $Repo --title $it.title --body-file $tmp | Out-Null
        Remove-Item $tmp
        if ($old.title -ne $it.title) { Write-Host "  ~ bytte titel på #$($old.number): $($old.title) -> $($it.title)" -ForegroundColor Yellow }
        else { Write-Host "  = uppdaterade #$($old.number) $($it.title)" }
        return [pscustomobject]@{ number = $old.number; title = $it.title; url = $old.url; isNew = $false }
    }
    $cmd = @('issue','create','--repo',$Repo,'--title',$it.title,'--body-file',$tmp,'--milestone',$Milestone)
    foreach ($l in $it.labels) { $cmd += @('--label', $l) }
    $url = (Invoke-Gh @cmd).Trim().Split("`n")[-1].Trim()
    Remove-Item $tmp
    $num = [int]($url -replace '.*/issues/','')
    $obj = [pscustomobject]@{ number = $num; title = $it.title; url = $url; isNew = $true }
    $existing[$key] = $obj
    Write-Host "  + skapade #$num $($it.title)" -ForegroundColor Green
    return $obj
}
function Add-ToProject($issue) {
    return (Invoke-Gh project item-add $ProjectNo --owner $Owner --url $issue.url --format json --jq .id).Trim()
}

# --- 3. Epics ----------------------------------------------------------------
Write-Host '== Skapar epics' -ForegroundColor Cyan
$epicIssue = @{}
foreach ($ep in $data.epics) {
    $iss = Ensure-Issue $ep
    $epicIssue[$ep.key] = $iss
    $item = Add-ToProject $iss
    Set-Fields $item $ep $iss.isNew
}

# --- 4. Stories och missbruksberättelser som sub-issues ----------------------
Write-Host '== Skapar stories och missbruksberättelser' -ForegroundColor Cyan
$subs = @{}
foreach ($ep in $data.epics) {
    $n = $epicIssue[$ep.key].number
    $subs[$ep.key] = @((Invoke-Gh api "repos/$Repo/issues/$n/sub_issues" --jq '.[].number') -split "`n" | Where-Object { $_ })
}
foreach ($it in $data.items) {
    $iss = Ensure-Issue $it
    $parent = $epicIssue[$it.epic]
    if ($subs[$it.epic] -notcontains "$($iss.number)") {
        $dbId = (Invoke-Gh api "repos/$Repo/issues/$($iss.number)" --jq .id).Trim()
        Invoke-Gh api -X POST "repos/$Repo/issues/$($parent.number)/sub_issues" -F "sub_issue_id=$dbId" | Out-Null
        Write-Host "    kopplad som sub-issue till #$($parent.number)"
    }
    $item = Add-ToProject $iss
    Set-Fields $item $it $iss.isNew
}

# --- 5. Stäng färdiga docs-issues för Del A ----------------------------------
Write-Host '== Stänger färdiga docs-issues' -ForegroundColor Cyan
$done = @{
    1 = 'Klart i docs/01-foretaget.md.'
    2 = 'Klart i docs/02-kundfragor.md.'
    3 = 'Klart i docs/03-use-cases.md.'
    4 = 'Klart i docs/04-user-stories.md. Stories och missbruksberättelser finns nu också som issues.'
    5 = 'Klart i docs/05-design/ (skisser, wireframes och prototyp på GitHub Pages).'
    6 = 'Klart i docs/06-teknisk-plan.md.'
    7 = 'README länkar till alla delar, prototypen och GitHub Project.'
    9 = 'Project uppsatt med fält, iterationer, fyra vyer och automatiseringar. Epics, stories och missbruksberättelser tillagda.'
}
foreach ($n in $done.Keys | Sort-Object) {
    $state = (Invoke-Gh issue view $n --repo $Repo --json state --jq .state).Trim()
    if ($state -eq 'OPEN') {
        Invoke-Gh issue close $n --repo $Repo --reason completed --comment $done[$n] | Out-Null
        Write-Host "  stängde #$n" -ForegroundColor Green
    }
}

Write-Host ''
Write-Host 'Klart! Öppna https://github.com/users/pauline8712/projects/13 och kontrollera.' -ForegroundColor Cyan
Write-Host 'Kvar att stänga själv när de är klara: #8 (AI-logg) och #10 (skärmdumpar).'
