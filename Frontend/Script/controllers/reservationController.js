app.controller("ReservationController", function ($scope, $http) {
  const apiUrl = "http://localhost:44313/api/reservations";

  $scope.reservations = [];
  $scope.clients = [];
  $scope.phoneNumbers = [];

  $scope.selectedClient = "";
  $scope.selectedPhoneNumber = "";

 $scope.loadReservations = function () {
  $http.get(apiUrl).then(function (res) {
    $scope.reservations = res.data;

    const clientMap = new Map();
    const phoneSet = new Set();

    res.data.forEach(item => {
      if (!clientMap.has(item.clientId)) {
        clientMap.set(item.clientId, {
          id: item.clientId,
          name: item.clientName
        });
      }
      phoneSet.add(item.phoneNumber);
    });

    $scope.clients = Array.from(clientMap.values());
    $scope.phoneNumbers = Array.from(phoneSet);
  });
};


  $scope.search = function () {
    $http.get(apiUrl).then(function (res) {
      $scope.reservations = res.data.filter(r => {
        return ($scope.selectedClient === "" || r.clientId === parseInt($scope.selectedClient))

            && ($scope.selectedPhoneNumber === "" || r.phoneNumber === $scope.selectedPhoneNumber);
      });
    });
  };

  $scope.loadReservations();
});
