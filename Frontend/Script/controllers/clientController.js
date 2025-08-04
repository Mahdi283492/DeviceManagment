app.controller("ClientController", function ($scope, $http, $uibModal, $timeout) {
  const clientUrl = "http://localhost:44313/api/clients";
  const reservationUrl = "http://localhost:44313/api/reservations";

  $scope.clients = [];
  $scope.filteredClients = [];
  $scope.successMessage = "";

  $scope.filters = { name: "", type: "" };

  $scope.loadClients = function () {
    $http.get(clientUrl).then(function (res) {
      $scope.clients = res.data;
      $scope.applyFilter();
    });
  };

  $scope.applyFilter = function () {
    const nameFilter = $scope.filters.name.toLowerCase().trim();
    const typeFilter = $scope.filters.type;
    $scope.filteredClients = $scope.clients.filter(function (c) {
      const matchesName = !nameFilter || c.name.toLowerCase().includes(nameFilter);
      const matchesType = typeFilter === "" || String(c.type) === typeFilter;
      return matchesName && matchesType;
    });
  };

  $scope.openClientModal = function (client = null) {
    const modalInstance = $uibModal.open({
      templateUrl: "clientModal.html",
      controller: "ClientModalController",
      resolve: { client: () => angular.copy(client) }
    });
    modalInstance.result.then(function () { $scope.loadClients(); });
  };

  $scope.deleteClient = function (client) {
    if (!client || !client.id) return;
    $http.delete(clientUrl + "/" + client.id).then(function () { $scope.loadClients(); });
  };

  $scope.reservePhoneNumber = function (client) {
    const modalInstance = $uibModal.open({
      templateUrl: "reserveModal.html",
      controller: "ReserveModalController",
      resolve: { clientId: () => client.id }
    });
    modalInstance.result.then(function () {
      $scope.successMessage = "Phone number reserved successfully.";
      $timeout(() => $scope.successMessage = "", 3000);
    });
  };

  $scope.unreservePhoneNumber = function (client) {
    const modalInstance = $uibModal.open({
      templateUrl: "unreserveModal.html",
      controller: "UnreserveModalController",
      resolve: { clientId: () => client.id }
    });
    modalInstance.result.then(function () {
      $scope.successMessage = "Phone number unreserved successfully.";
      $timeout(() => $scope.successMessage = "", 3000);
    });
  };

  $scope.loadClients();
});

app.controller("ClientModalController", function ($scope, $http, $uibModalInstance, client) {
  const clientUrl = "http://localhost:44313/api/clients";
  $scope.clientModalTitle = client ? "Edit Client" : "Add Client";
  $scope.clientData = client || { name: "", type: 0, birthDate: null };

  $scope.isAdult = function (birthDate) {
    if (!birthDate) return true;
    var today = new Date();
    var birth = new Date(birthDate);
    var age = today.getFullYear() - birth.getFullYear();
    var m = today.getMonth() - birth.getMonth();
    if (m < 0 || (m === 0 && today.getDate() < birth.getDate())) age--;
    return age >= 18;
  };

  $scope.saveClient = function () {
    if (!$scope.clientData.name || ($scope.clientData.type == 0 && !$scope.isAdult($scope.clientData.birthDate))) return;
    const method = client ? "put" : "post";
    const url = client ? clientUrl + "/" + client.id : clientUrl;
    $http[method](url, $scope.clientData).then(function () { $uibModalInstance.close(); });
  };
  $scope.cancelClient = function () { $uibModalInstance.dismiss("cancel"); };
});

app.controller("ReserveModalController", function ($scope, $http, $uibModalInstance, clientId) {
  $scope.phoneNumber = null;
  $scope.phoneNumbers = [];
  $http.get("http://localhost:44313/api/reservations/unreserved").then(function (res) {
    $scope.phoneNumbers = res.data;
  });
  $scope.reserve = function () {
    if (!$scope.phoneNumber) return;
    $http.post("http://localhost:44313/api/reservations/reserve", {
      clientId: clientId,
      phoneNumberId: $scope.phoneNumber
    }).then(function () { $uibModalInstance.close(); });
  };
  $scope.cancel = function () { $uibModalInstance.dismiss("cancel"); };
});

app.controller("UnreserveModalController", function ($scope, $http, $uibModalInstance, clientId) {
  $scope.phoneNumber = null;
  $scope.phoneNumbers = [];
  $http.get("http://localhost:44313/api/reservations/client/" + clientId).then(function (res) {
    $scope.phoneNumbers = res.data;
  });
  $scope.unreserve = function () {
    if (!$scope.phoneNumber) return;
    $http.post("http://localhost:44313/api/reservations/unreserve", {
      clientId: clientId,
      phoneNumberId: $scope.phoneNumber
    }).then(function () { $uibModalInstance.close(); });
  };
  $scope.cancel = function () { $uibModalInstance.dismiss("cancel"); };
});
