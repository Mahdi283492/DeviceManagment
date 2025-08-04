app.controller('PhoneStatusPerDeviceController', function($scope, $http) {
    $scope.selectedDevice = "";
    $scope.selectedStatus = "";
    $scope.devices = [];
    $scope.reportData = [];

    
    $http.get("http://localhost:44313/api/devices").then(function(response) {
        $scope.devices = response.data;
    });

    $scope.loadData = function() {
        var url = "http://localhost:44313/api/reports/phone-status-per-device";
        var params = [];
        if ($scope.selectedDevice !== "") params.push("deviceId=" + $scope.selectedDevice);
        if ($scope.selectedStatus !== "") params.push("status=" + $scope.selectedStatus);
        if (params.length > 0) url += "?" + params.join("&");

        $http.get(url).then(function(response) {
            $scope.reportData = response.data;
        }, function(error) {
            alert("Error loading data: " + error.statusText);
        });
    };

    $scope.loadData();
});
