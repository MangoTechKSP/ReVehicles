param([string]$Unity='E:\unity\editor\2019.4.18f1\Editor\Unity.exe',[string]$CloudLightSource='', [switch]$JumboOnly,[switch]$IntercontinentalStudy,[switch]$Study757,[switch]$Study753,[switch]$Study763,[switch]$Study762,[switch]$Study77w,[switch]$Study772,[switch]$Study789,[switch]$Study788,[switch]$Study78X,[switch]$Study333,[switch]$StudyConcorde,[switch]$Study380,[switch]$BayChecks,[switch]$SeatChecks,[switch]$GearChecks,[switch]$TaxiChecks,[switch]$PilotChecks,[switch]$ConcordeChecks,[switch]$DepartureChecks,[switch]$StageChecks,[switch]$HullChecks,[switch]$LandingChecks,[switch]$FlightChecks,[switch]$RunwayChecks,[switch]$GeometryFleet,[switch]$CabinChecks,[switch]$DoorFleet,[switch]$XlrOnly,[switch]$XlrChecksOnly,[switch]$SeatStudy,[switch]$EightOnly,[switch]$AcfOnly,[switch]$NgOnly,[switch]$CeoOnly,[switch]$SevenOnly,[switch]$SevenAndChecks,[switch]$A319Only,[switch]$A319AndChecks,[switch]$A319ChecksOnly,[switch]$ErOnly,[switch]$ErAndChecks,[switch]$ErChecksOnly,[switch]$ClFamily,[switch]$Neo19Only,[switch]$Neo19AndChecks,[switch]$Neo19ChecksOnly,[switch]$A318Only,[switch]$A318AndChecks,[switch]$A318ChecksOnly,[switch]$OriginalOnly,[switch]$OriginalAndChecks,[switch]$OriginalChecksOnly,[switch]$SixOnly,[switch]$SixAndChecks,[switch]$SixChecksOnly,[switch]$FiveOnly,[switch]$FiveAndChecks,[switch]$FiveChecksOnly,[switch]$FourOnly,[switch]$FourAndChecks,[switch]$FourChecksOnly,[switch]$ClOnly,[switch]$ClAndChecks,[switch]$ClChecksOnly,[switch]$ClassicOnly,[switch]$ClassicAndChecks,[switch]$ClassicChecksOnly)
$ErrorActionPreference='Stop'
$root=(Resolve-Path "$PSScriptRoot\..").Path
$studio="$root\.work\Studio"
if ($CloudLightSource) {
    if (!(Test-Path -LiteralPath $CloudLightSource -PathType Leaf)) {throw 'Missing ReAtmo CloudLightApi.cs'}
    $studio="$root\.work\CloudStudio"
}
New-Item -ItemType Directory -Force "$root\.work","$root\Pics" | Out-Null
function Invoke-RVStudio([string]$options,[string]$log) {
    $offline=if($env:RV_OFFLINE_PREVIEW -eq '1'){'-noUpm'}else{''}
    $job=Start-Process -FilePath $Unity -WindowStyle Hidden -ArgumentList "-batchmode $offline -force-d3d11 -quit $options -logFile `"$root\.work\$log.log`"" -PassThru
    $job.WaitForExit()
    Select-String -Path "$root\.work\$log.log" -Pattern 'error CS|Exception:|RVTEST|FITPANEL|FITOUT|FITMISS|FITCREW|Aborting batchmode|Renderer:' | Select-Object -Last 48 | ForEach-Object {$_.Line}
    if ($job.ExitCode -ne 0) {throw "Unity exit $($job.ExitCode)"}
}
if (!(Test-Path "$studio\Assets")) {Invoke-RVStudio "-createProject `"$studio`"" "unity-init"}
$folder="$studio\Assets\Editor"
New-Item -ItemType Directory -Force $folder | Out-Null
if ($CloudLightSource) {
    Copy-Item -LiteralPath $CloudLightSource -Destination "$folder\RVProviderUnderTest.cs" -Force
    Copy-Item -LiteralPath "$root\tests\CloudProbe.cs" -Destination "$folder\RVCloudHarness.cs" -Force
}
foreach($file in 'ForwardShell','Overhead737','MaxLavatory','MobileStairs','PassengerStair','AircraftHulls','AircraftForces','JetExhaust','RunwayDynamics','Jet','GearGesture','FlightDeckPointer','AircraftInput','CabinBins','Evacuation','CloudLightBridge','DeckDoor','DeckPassage','XlrFuel','XlrGear','XlrWing','XlrSuite','XlrPassenger','XlrSeats','XlrCabin','DeckTextiles','DeckLiner','BoeingGrip','MaxQuadrant','MaxRadio','MaxModes','MaxSelectors','MaxGlass','SeatHardware','CrewChair','CrewHarness','Neo19Engine','Neo19Seats','Neo19Cabin','Neo19Deck','Neo19Displays','A318Gear','A318Body','A318Seats','A318Tail','A318Cabin','A318Deck','A318Displays','OriginalBody','OriginalTail','OriginalDeck','OriginalDisplays','OriginalEngine','OriginalReverse','OriginalSeats','OriginalCabin','SixBody','SixGear','SixTail','SixDeck','SixSeats','SixCabin','FiveBody','FiveGate','FiveDeck','FiveSeats','FiveCabin','FourDeck','FourSeats','FourCabin','FourSkid','FourStrike','ClBody','ClGear','ClWing','ClEngine','ClCabin','ClDeck','ClDisplays','ClassicBody','IaeEngine','ClassicSeats','ClassicCabin','ClassicDeck','ClassicDisplays','ErBody','ErSkid','ErSeats','ErCabin','ErDeck','ErDisplays','A319Hull','A319Body','A319Stairs','A319Seats','A319Cabin','A319Deck','A319Displays','SevenCollision','SevenBody','SevenWing','SevenSeats','SevenCabin','CeoWing','CeoEngine','CeoSeats','CeoCabin','CeoFlightDeck','CeoDisplays','NGSeats','NGCabin','NgWinglet','NgEngine','NGDeck','NGDetails','NGAvionics','MaxFamily','MaxEightCabin','MaxEightSeats','AcfBody','AcfSeats','AcfCabin','AirbusBody','AirbusCabin','AirbusNose','AirbusWing','AirbusDeck','DeckFinish','AirbusDetails','MaxDetails','GearDetail','Interior','Shell','Wing','Mechanisms','Occupants','Nose','Deck','Avionics','DistanceModel','Livery','JetModel','Crown','Markings','CabinFurniture','PanelDetail','Overhead','AircraftLights') {Copy-Item "$root\src\$file.cs" "$folder\$file.cs" -Force}
Copy-Item "$root\tools\Neo19Studio.cs" "$folder\Neo19Studio.cs" -Force
Copy-Item "$root\tools\Studio.cs" "$folder\Studio.cs" -Force
Copy-Item "$root\tools\XlrStudio.cs" "$folder\XlrStudio.cs" -Force
Get-ChildItem "$root\src\Jumbo*.cs" | Copy-Item -Destination $folder -Force
Get-ChildItem "$root\src\B757*.cs","$root\src\WheelBay.cs" | Where-Object Name -notlike '*Controller.cs' | Copy-Item -Destination $folder -Force
Get-ChildItem "$root\src\Boeing757*.cs" | Copy-Item -Destination $folder -Force
Get-ChildItem "$root\src\B767*.cs" | Copy-Item -Destination $folder -Force
Get-ChildItem "$root\src\Boeing767*.cs" | Copy-Item -Destination $folder -Force
Copy-Item "$root\tools\JumboStudio.cs" "$folder\JumboStudio.cs" -Force
Copy-Item "$root\tools\B757Studio.cs" "$folder\B757Studio.cs" -Force
Copy-Item "$root\tools\B757StretchStudio.cs" "$folder\B757StretchStudio.cs" -Force
Copy-Item "$root\tools\B767Studio.cs" "$folder\B767Studio.cs" -Force
Copy-Item "$root\tools\B767ShortStudio.cs" "$folder\B767ShortStudio.cs" -Force
Get-ChildItem "$root\src\B777*.cs" | Copy-Item -Destination $folder -Force
Get-ChildItem "$root\src\Boeing777*.cs" | Copy-Item -Destination $folder -Force
Get-ChildItem "$root\src\B772*.cs" | Copy-Item -Destination $folder -Force
Get-ChildItem "$root\src\Boeing772*.cs" | Copy-Item -Destination $folder -Force
Copy-Item "$root\tools\B777Studio.cs" "$folder\B777Studio.cs" -Force
Get-ChildItem "$root\src\B789*.cs" | Copy-Item -Destination $folder -Force
Get-ChildItem "$root\src\Boeing789*.cs","$root\src\Boeing788*.cs","$root\src\Boeing78X*.cs" | Copy-Item -Destination $folder -Force
Copy-Item "$root\tools\B789Studio.cs" "$folder\B789Studio.cs" -Force
Get-ChildItem "$root\src\A333*.cs","$root\src\Airbus333*.cs" | Copy-Item -Destination $folder -Force
Copy-Item "$root\tools\A333Studio.cs" "$folder\A333Studio.cs" -Force
Get-ChildItem "$root\src\Concorde*.cs" | Copy-Item -Destination $folder -Force
foreach($file in 'AirframeFracture','ImpactDamage','WreckEffects') {Copy-Item "$root\src\$file.cs" "$folder\$file.cs" -Force}
$oldDebris="$folder\AirframeDebris.cs"
if(Test-Path -LiteralPath $oldDebris){Remove-Item -LiteralPath $oldDebris}
foreach($component in 'AirframeDebris','WreckSkin') {
    Copy-Item "$root\src\$component.cs" "$studio\Assets\$component.cs" -Force
}
# A failed editor compile can remove the runtime DLL while Unity still
# considers the unchanged runtime scripts imported. Invalidate just that cache.
if (!(Test-Path -LiteralPath "$studio\Library\ScriptAssemblies\Assembly-CSharp.dll") -or
    !(Test-Path -LiteralPath "$studio\Library\ScriptAssemblies\Assembly-CSharp-Editor.dll") -or
    ((Test-Path "$root\.work\render.log") -and (Select-String -Path "$root\.work\render.log" -Pattern "error CS" -Quiet))) {
    Set-Content -LiteralPath "$studio\Assets\RuntimeCompileStamp.cs" -Value "// Runtime reimport $([DateTime]::UtcNow.Ticks)" -Encoding Ascii
}
Copy-Item "$root\tools\ConcordeStudio.cs" "$folder\ConcordeStudio.cs" -Force
Get-ChildItem "$root\src\A388*.cs","$root\src\Airbus380.cs" | Where-Object Name -ne 'A388FlightSound.cs' | Copy-Item -Destination $folder -Force
Copy-Item "$root\tools\EditorModels.cs" "$folder\EditorModels.cs" -Force
$law = "#define RV_GUIDANCE_TESTS" + [Environment]::NewLine + [IO.File]::ReadAllText("$root\src\Guidance.cs")
[IO.File]::WriteAllText("$folder\RVGuidance.cs",$law)
Copy-Item "$root\tests\LandingHost.cs" "$folder\LandingHost.cs" -Force
Copy-Item "$root\tests\FlightHost.cs" "$folder\FlightHost.cs" -Force
Copy-Item "$root\tests\RunwayHost.cs" "$folder\RunwayHost.cs" -Force
Copy-Item "$root\tools\A388Studio.cs" "$folder\A388Studio.cs" -Force
$boardingSource=[IO.File]::ReadAllText("$root\src\SupersonicEgress.cs").Replace('hatch.tag="Airlock"','hatch.tag="Untagged"')
[IO.File]::WriteAllText("$folder\BoardingUnderTest.cs","namespace BoardingTest {`n$boardingSource`n}")
Copy-Item "$root\tests\BoardingHost.cs" "$folder\BoardingHost.cs" -Force
# Wrap the unmodified view source in the editor test namespace to inject
# deterministic input and substitute only unavailable game services.
$crewSource=[IO.File]::ReadAllText("$root\src\NativeCrew.cs").Replace('Object.Destroy(', 'Object.DestroyImmediate(')
[IO.File]::WriteAllText("$folder\CrewUnderTest.cs","namespace CrewTest {`n$crewSource`n}")
Copy-Item "$root\tests\CrewHost.cs" "$folder\CrewHost.cs" -Force
$viewSource=[IO.File]::ReadAllText("$root\src\CabinView.cs")
[IO.File]::WriteAllText("$folder\CabinUnderTest.cs","namespace DeckTest {`n$viewSource`n}")
Copy-Item "$root\tests\BayHost.cs" "$folder\BayHost.cs" -Force
Copy-Item "$root\tests\FleetFit.cs" "$folder\FleetFit.cs" -Force
Copy-Item "$root\tests\CabinHost.cs" "$folder\CabinHost.cs" -Force
$method=if($CloudLightSource){'CloudProbe.Run'}elseif($BayChecks){'Studio.BayChecks'}elseif($SeatChecks){'Studio.SeatChecks'}elseif($GearChecks){'Studio.GearChecks'}elseif($TaxiChecks){'RunwayHost.TaxiChecks'}elseif($PilotChecks){'RunwayHost.PilotChecks'}elseif($ConcordeChecks){'RunwayHost.ConcordeChecks'}elseif($DepartureChecks){'RunwayHost.Departures'}elseif($StageChecks){'RunwayHost.Keyboard'}elseif($HullChecks){'RunwayHost.Hulls'}elseif($LandingChecks){'RunwayHost.Landings'}elseif($FlightChecks){'RunwayHost.Flights'}elseif($RunwayChecks){'RunwayHost.Run'}elseif($CabinChecks){'Studio.CabinChecks'}elseif($GeometryFleet){'Studio.GeometryFleet'}elseif($Study757){'Studio.Study757'}elseif($Study753){'Studio.Study753'}elseif($Study763){'Studio.Study763'}elseif($Study762){'Studio.Study762'}elseif($Study77w){'Studio.Study77w'}elseif($Study772){'Studio.Study772'}elseif($Study789){'Studio.Study789'}elseif($Study788){'Studio.Study788'}elseif($Study78X){'Studio.Study78X'}elseif($Study333){'Studio.Study333'}elseif($StudyConcorde){'Studio.StudyConcorde'}elseif($Study380){'Studio.Study380'}elseif($IntercontinentalStudy){'Studio.IntercontinentalStudy'}elseif($JumboOnly){'Studio.JumboOnly'}elseif($DoorFleet){'Studio.DoorFleet'}elseif($XlrOnly){'Studio.XlrOnly'}elseif($XlrChecksOnly){'Studio.XlrChecksOnly'}elseif($SeatStudy){'Studio.SeatStudy'}elseif($Neo19Only){'Studio.Neo19Only'}elseif($Neo19AndChecks){'Studio.Neo19AndChecks'}elseif($Neo19ChecksOnly){'Studio.Neo19ChecksOnly'}elseif($A318Only){'Studio.A318Only'}elseif($A318AndChecks){'Studio.A318AndChecks'}elseif($A318ChecksOnly){'Studio.A318ChecksOnly'}elseif($ClFamily){'Studio.ClFamily'}elseif($OriginalOnly){'Studio.OriginalOnly'}elseif($OriginalChecksOnly){'Studio.OriginalChecksOnly'}elseif($OriginalAndChecks){'Studio.OriginalAndChecks'}elseif($SixOnly){'Studio.SixOnly'}elseif($SixChecksOnly){'Studio.SixChecksOnly'}elseif($SixAndChecks){'Studio.SixAndChecks'}elseif($FiveOnly){'Studio.FiveOnly'}elseif($FiveChecksOnly){'Studio.FiveChecksOnly'}elseif($FiveAndChecks){'Studio.FiveAndChecks'}elseif($FourOnly){'Studio.FourOnly'}elseif($FourChecksOnly){'Studio.FourChecksOnly'}elseif($FourAndChecks){'Studio.FourAndChecks'}elseif($ClOnly){'Studio.ClOnly'}elseif($ClChecksOnly){'Studio.ClChecksOnly'}elseif($ClAndChecks){'Studio.ClAndChecks'}elseif($ClassicOnly){'Studio.ClassicOnly'}elseif($ClassicAndChecks){'Studio.ClassicAndChecks'}elseif($ClassicChecksOnly){'Studio.ClassicChecksOnly'}elseif($ErOnly){'Studio.ErOnly'}elseif($ErAndChecks){'Studio.ErAndChecks'}elseif($ErChecksOnly){'Studio.ErChecksOnly'}elseif($A319ChecksOnly){'Studio.A319ChecksOnly'}elseif($A319Only){'Studio.A319Only'}elseif($A319AndChecks){'Studio.A319AndChecks'}elseif($SevenAndChecks){'Studio.SevenAndChecks'}elseif($SevenOnly){'Studio.SevenOnly'}elseif($CeoOnly){'Studio.CeoOnly'}elseif($NgOnly){'Studio.NgOnly'}elseif($AcfOnly){'Studio.AcfOnly'}elseif($EightOnly){'Studio.EightOnly'}else{'Studio.Run'}
Invoke-RVStudio "-projectPath `"$studio`" -executeMethod $method" 'render'
