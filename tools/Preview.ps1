param([string]$Unity='E:\unity\editor\2019.4.18f1\Editor\Unity.exe',[switch]$EightOnly,[switch]$AcfOnly,[switch]$NgOnly,[switch]$CeoOnly,[switch]$SevenOnly,[switch]$SevenAndChecks,[switch]$A319Only,[switch]$A319AndChecks,[switch]$A319ChecksOnly,[switch]$ErOnly,[switch]$ErAndChecks,[switch]$ErChecksOnly,[switch]$FourOnly,[switch]$FourAndChecks,[switch]$FourChecksOnly,[switch]$ClOnly,[switch]$ClAndChecks,[switch]$ClChecksOnly,[switch]$ClassicOnly,[switch]$ClassicAndChecks,[switch]$ClassicChecksOnly)
$ErrorActionPreference='Stop'
$root=(Resolve-Path "$PSScriptRoot\..").Path
$studio="$root\.work\Studio"
New-Item -ItemType Directory -Force "$root\.work","$root\Pics" | Out-Null
function Invoke-RVStudio([string]$options,[string]$log) {
    $job=Start-Process -FilePath $Unity -WindowStyle Hidden -ArgumentList "-batchmode -force-d3d11 -quit $options -logFile `"$root\.work\$log.log`"" -PassThru
    $job.WaitForExit()
    Select-String -Path "$root\.work\$log.log" -Pattern 'error CS|Exception:|RVTEST|Aborting batchmode|Renderer:' | Select-Object -Last 48 | ForEach-Object {$_.Line}
    if ($job.ExitCode -ne 0) {throw "Unity exit $($job.ExitCode)"}
}
if (!(Test-Path "$studio\Assets")) {Invoke-RVStudio "-createProject `"$studio`"" "unity-init"}
$folder="$studio\Assets\Editor"
New-Item -ItemType Directory -Force $folder | Out-Null
foreach($file in 'Jet','FourDeck','FourSeats','FourCabin','FourSkid','FourStrike','ClBody','ClGear','ClWing','ClEngine','ClCabin','ClDeck','ClDisplays','ClassicBody','IaeEngine','ClassicSeats','ClassicCabin','ClassicDeck','ClassicDisplays','ErBody','ErSkid','ErSeats','ErCabin','ErDeck','ErDisplays','A319Hull','A319Body','A319Stairs','A319Seats','A319Cabin','A319Deck','A319Displays','SevenCollision','SevenBody','SevenWing','SevenSeats','SevenCabin','CeoWing','CeoEngine','CeoSeats','CeoCabin','CeoFlightDeck','CeoDisplays','NGSeats','NGCabin','NgWinglet','NgEngine','NGDeck','NGDetails','NGAvionics','MaxFamily','MaxEightCabin','MaxEightSeats','AcfBody','AcfSeats','AcfCabin','AirbusBody','AirbusCabin','AirbusNose','AirbusWing','AirbusDeck','DeckFinish','AirbusDetails','MaxDetails','GearDetail','Interior','Shell','Wing','Mechanisms','Occupants','Nose','Deck','Avionics','DistanceModel','Livery','JetModel','Crown','Markings','CabinFurniture','PanelDetail','Overhead','AircraftLights') {Copy-Item "$root\src\$file.cs" "$folder\$file.cs" -Force}
Copy-Item "$root\tools\Studio.cs" "$folder\Studio.cs" -Force
$method=if($FourOnly){'Studio.FourOnly'}elseif($FourChecksOnly){'Studio.FourChecksOnly'}elseif($FourAndChecks){'Studio.FourAndChecks'}elseif($ClOnly){'Studio.ClOnly'}elseif($ClChecksOnly){'Studio.ClChecksOnly'}elseif($ClAndChecks){'Studio.ClAndChecks'}elseif($ClassicOnly){'Studio.ClassicOnly'}elseif($ClassicAndChecks){'Studio.ClassicAndChecks'}elseif($ClassicChecksOnly){'Studio.ClassicChecksOnly'}elseif($ErOnly){'Studio.ErOnly'}elseif($ErAndChecks){'Studio.ErAndChecks'}elseif($ErChecksOnly){'Studio.ErChecksOnly'}elseif($A319ChecksOnly){'Studio.A319ChecksOnly'}elseif($A319Only){'Studio.A319Only'}elseif($A319AndChecks){'Studio.A319AndChecks'}elseif($SevenAndChecks){'Studio.SevenAndChecks'}elseif($SevenOnly){'Studio.SevenOnly'}elseif($CeoOnly){'Studio.CeoOnly'}elseif($NgOnly){'Studio.NgOnly'}elseif($AcfOnly){'Studio.AcfOnly'}elseif($EightOnly){'Studio.EightOnly'}else{'Studio.Run'}
Invoke-RVStudio "-projectPath `"$studio`" -executeMethod $method" 'render'
