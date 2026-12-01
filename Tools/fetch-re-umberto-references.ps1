# Private research downloads. IPv4 avoids the local IPv6 Wikimedia access block.
$ErrorActionPreference='Stop'
$referenceRoot=Join-Path (Split-Path $PSScriptRoot) 'contextonly/PantelleriaHullResearch/Italy/ReUmberto'
New-Item -ItemType Directory -Path $referenceRoot -Force | Out-Null
$references=@{
 'Brassey-1896.jpg'='https://upload.wikimedia.org/wikipedia/commons/9/9c/Re_Umberto_class_battleship_diagrams_Brasseys_1896.jpg'
 'Noble-1906-barbette.jpg'='https://upload.wikimedia.org/wikipedia/commons/b/ba/Re_Umberto_13.5_inch_gun_barbette_right_elevation.jpg'
 'Brassey-1894.png'='https://upload.wikimedia.org/wikipedia/commons/f/fa/Re_Umberto_-_Brassey%27s_Naval_Annual_1894.png'
 'Official-photo.jpg'='https://upload.wikimedia.org/wikipedia/commons/2/2e/Corazzata_Re_Umberto_foto_ufficiale.jpg'
 'Marina-dimensions.html'='https://www.marina.difesa.it/noi-siamo-la-marina/pilastro-operativo/mezzi/mezzi-storici/Pagine/PQRS/re_umberto.aspx'
}
foreach($reference in $references.GetEnumerator()) {
 & curl.exe -4 -L --fail --max-time 40 -o (Join-Path $referenceRoot $reference.Key) $reference.Value
 if($LASTEXITCODE -ne 0){throw "Could not download $($reference.Key)."}
}
