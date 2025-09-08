# Create and Start Service
sc create SnowSyncCoreService BinPath=d:/git/servicenow/snowsynccore/SnowSyncCoreService/bin/Debug/netcoreapp3.1/SnowSyncCoreService.exe
sc start SnowSyncCoreService

# Stop and Remove Service
sc stop SnowSyncCoreService
sc delete SnowSyncCoreService

