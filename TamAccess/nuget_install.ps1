#$PROJECT=$(split-path -leaf $pwd)
#$rel = "trunk"
#pwd | %{$_.path -match "RELEASE-(.*?)\\" > $null;}
#if ($Matches.Count -gt 1) { $rel = $Matches[1]}
#if ($rel -eq "trunk") { 
#	$rel = "0.0.0.99"; 
#	$pkgPath = $("//vmtamai001/e$/Web/TAM/NuGet/Packages/" + $($PROJECT.ToString().ToLower()) + "/" + $rel);
#	if (Test-Path $pkgPath) {
#		Remove-Item -Recurse -Force $pkgPath;
#	}
#}
#echo "generating Release: $rel"

#nuget pack $PROJECT".csproj" -symbols -version $rel
nuget pack "TamAccess.csproj" -symbols -verbosity detailed

#nuget add -source \\vmtamai001\e$\Web\TAM\NuGet\Packages -expand -verbosity detailed $PROJECT"."$rel.symbols.nupkg
#nuget push -source http://tam-integration.austria.local/NuGet/api/v2/package -verbosity detailed $PROJECT"."$rel.symbols.nupkg TAM
