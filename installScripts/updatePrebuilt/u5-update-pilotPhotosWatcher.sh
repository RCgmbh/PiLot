#!/bin/bash

# This will download the prebuilt package for PiLot Photos Watcher and copy
# the files to the program directory. As it does not include config files,
# it is not suited for initial installation
# usage: sudo sh u5-update-pilotPhotosWatcher.sh net9.0

if [ `whoami` != root ]; then
	echo Please run this script using sudo
	exit
fi
if [ "$#" -ne 1 ]; then
	echo please pass net version as parameter, e.g. sudo sh u5-update-pilotPhotosWatcher.sh net9.0
	exit
fi
echo downloading release
wget https://roethenmund.biz/pilot/pilotphotoswatcher_$1.tar.gz
if [ -e pilotphotoswatcher_$1.tar.gz ]; then
	echo stopping services
	systemctl stop photosWatcher
	echo installing application
	mkdir temp
	tar zxf pilotphotoswatcher_$1.tar.gz -C temp
	mv /opt/pilotphotoswatcher/PiLot.PhotosWatcher.dll.config temp/app
	rm -r /opt/pilotphotoswatcher/*
	mv temp/app/* /opt/pilotphotoswatcher
	echo starting services
	systemctl start photosWatcher
	echo cleaning up
	rm -r temp
	rm pilotphotoswatcher_$1.tar.gz
	echo done
else
	echo Download failed. Exiting.
fi