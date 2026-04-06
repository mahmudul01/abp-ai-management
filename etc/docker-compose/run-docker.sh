#!/bin/bash

if [[ ! -d certs ]]
then
    mkdir certs
    cd certs/
    if [[ ! -f localhost.pfx ]]
    then
        dotnet dev-certs https -v -ep localhost.pfx -p dd276bab-673f-4a41-861b-0c52bde756b5 -t
    fi
    cd ../
fi

docker-compose up -d
