    param(
    [string]$ContainerName = "1c568fd31666"
)

# Bucle infinito
while ($true) {
    try {
        Write-Output "$(Get-Date) - Intentando iniciar el contenedor $ContainerName"
        docker start $ContainerName | Out-Null
    }
    catch {
        Write-Output "$(Get-Date) - Error: $_"
    }

    Start-Sleep -Seconds 15
}
