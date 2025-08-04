window.app = angular.module("deviceApp", ["ui.bootstrap"]);

app.controller("DeviceController", function ($scope, $http, $uibModal, $timeout) {
  const baseUrl = "http://localhost:44313/api/devices";

  $scope.devices = [];
  $scope.filteredDevices = [];
  $scope.searchTerm = "";
  $scope.message = "";
  $scope.messageType = "";

  $scope.loadDevices = function () {
    $http.get(baseUrl).then(function (res) {
      $scope.devices = res.data;
      $scope.filteredDevices = angular.copy($scope.devices);
    });
  };

  $scope.searchDevice = function () {
    const term = $scope.searchTerm?.toLowerCase().trim() || "";
    if (!term) {
      $scope.filteredDevices = angular.copy($scope.devices);
    } else {
      $scope.filteredDevices = $scope.devices.filter(device =>
        device.name.toLowerCase().includes(term)
      );
    }
  };

  $scope.openAddModal = function () {
    var modalInstance = $uibModal.open({
      templateUrl: "deviceModal.html",
      controller: "ModalController",
      resolve: {
        mode: () => "add",
        device: () => null
      }
    });
    modalInstance.result.then(function () {
      $scope.showMessage("Device added successfully.", "success");
      $scope.loadDevices();
    });
  };

  $scope.openEditModal = function (device) {
    var modalInstance = $uibModal.open({
      templateUrl: "deviceModal.html",
      controller: "ModalController",
      resolve: {
        mode: () => "edit",
        device: () => angular.copy(device)
      }
    });
    modalInstance.result.then(function () {
      $scope.showMessage("Device updated successfully.", "success");
      $scope.loadDevices();
    });
  };

  $scope.deleteDevice = function (device) {
    if (!device || !device.id) {
      $scope.showMessage("Device information is missing.", "error");
      return;
    }
    if (!confirm("Are you sure you want to delete this device?")) return;

    $http.delete(`${baseUrl}/${device.id}`).then(() => {
      $scope.showMessage("Device deleted successfully.", "success");
      $scope.loadDevices();
    }).catch(function (err) {
      $scope.showMessage(err.data || "Error deleting device.", "error");
    });
  };

  $scope.showMessage = function (text, type) {
    $scope.message = text;
    $scope.messageType = type;
    $timeout(() => { $scope.message = ""; }, 3000);
  };

  $scope.loadDevices();
});

app.controller("ModalController", function ($scope, $http, $uibModalInstance, mode, device) {
  const baseUrl = "http://localhost:44313/api/devices";
  $scope.modalTitle = mode === "add" ? "Add Device" : "Edit Device";
  $scope.deviceName = device ? device.name : "";
  $scope.error = "";

  $scope.save = function () {
    const name = $scope.deviceName?.trim();
    if (!name) {
      $scope.error = "Device name is required.";
      return;
    }

    if (mode === "add") {
      $http.post(baseUrl, { name }).then(() => $uibModalInstance.close())
        .catch(err => $scope.error = err.data || "Unexpected error occurred.");
    } else {
      $http.put(`${baseUrl}/${device.id}`, { name }).then(() => $uibModalInstance.close())
        .catch(err => $scope.error = err.data || "Unexpected error occurred.");
    }
  };

  $scope.cancel = function () {
    $uibModalInstance.dismiss("cancel");
  };
});
