#!/bin/sh

if [ `whoami` != root ]; then
    echo Please run this script using sudo
    exit
fi

# create directory
mkdir /opt/pilottilesdownloader/		# application binaries

# install application
cp -r resources/pilottilesdownloader/* /opt/pilottilesdownloader/

# configure service, don't enable or start
cp resources/tilesDownloader.service /etc/systemd/system/tilesDownloader.service
chmod 0644 /etc/systemd/system/tilesDownloader.service
systemctl daemon-reload
systemctl enable tilesDownloader
systemctl start tilesDownloader

echo Done. Stop the service when on a metered connection.