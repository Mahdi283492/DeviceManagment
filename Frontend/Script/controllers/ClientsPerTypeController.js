app.controller('ClientsPerTypeController', function($scope, $http) {
    $scope.selectedType = "";
    $scope.reportData = [];

    $scope.loadData = function() {
        var url = "http://localhost:44313/api/reports/clients-per-type";
        if ($scope.selectedType !== "") {
            url += "?typeId=" + $scope.selectedType;
        }
        $http.get(url).then(function(response) {
            $scope.reportData = response.data;
        }, function(error) {
            alert("Error loading data: " + error.statusText);
        });
    };

    $scope.loadData();
});
