#!/bin/sh
# The bot reads GoogleApiWrapper/credentials.json, token.json and UtilFiles/ relative to the
# working directory, so always run it from the folder this script lives in.
cd "$(dirname "$0")" || exit 1
exec dotnet ProjectNoctis.dll "$@"
