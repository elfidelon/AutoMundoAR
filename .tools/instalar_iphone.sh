#!/bin/zsh
# Compila el proyecto de Xcode de Builds/iOS, lo firma, lo instala y lo abre en el iPhone de Fidel.
# Antes: Unity -batchmode -projectPath ~/AutoMundoAR -executeMethod GenerarIos.GenerarYSalir
set -e
cd ~/AutoMundoAR
DISPOSITIVO=${1:-9472F547-76A2-56F6-9960-B9BDF1D3CDE0}   # iPhone de Fidel (devicectl)
UDID=${2:-00008110-00096CA6143A201E}                      # el mismo iPhone para xcodebuild
BUNDLE=com.lasallebajio.automundoar

echo "== Compilando y firmando en Xcode…"
xcodebuild -project Builds/iOS/Unity-iPhone.xcodeproj -scheme Unity-iPhone -configuration Release \
  -destination "platform=iOS,id=$UDID" -allowProvisioningUpdates -allowProvisioningDeviceRegistration \
  DEVELOPMENT_TEAM=4XW6Y82422 CODE_SIGN_STYLE=Automatic -derivedDataPath Builds/iOS-dd build \
  > Logs/xcodebuild.log 2>&1 || { tail -40 Logs/xcodebuild.log; exit 1; }
APP=Builds/iOS-dd/Build/Products/Release-iphoneos/AutoMundoAR.app
echo "== Instalando en el iPhone…"
xcrun devicectl device install app --device $DISPOSITIVO $APP
echo "== Abriendo la app…"
xcrun devicectl device process launch --device $DISPOSITIVO $BUNDLE || echo "== Instalada, pero no se pudo abrir: desbloquea el iPhone y ábrela tú."
echo "== Listo: $APP"
