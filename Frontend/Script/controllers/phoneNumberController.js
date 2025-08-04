app.controller("PhoneNumberController", function ($scope, $http, $uibModal, $timeout) {
  const phoneUrl = "http://localhost:44313/api/phonenumbers";
  const deviceUrl = "http://localhost:44313/api/devices";

  $scope.phoneNumbers = [];
  $scope.filteredPhones = [];
  $scope.devices = [];
  $scope.searchTerm = "";
  $scope.selectedDevice = "";
  $scope.successMessage = "";

  $scope.loadPhones = function () {
    $http.get(phoneUrl).then(function (res) {
      $scope.phoneNumbers = res.data;
      $scope.filteredPhones = res.data;
    });
  };

  $scope.loadDevices = function () {
    $http.get(deviceUrl).then(function (res) {
      $scope.devices = res.data;
    });
  };

  $scope.search = function () {
    const term = $scope.searchTerm?.toLowerCase().trim() || "";
    const selectedDevice = $scope.selectedDevice?.toLowerCase().trim() || "";

    $scope.filteredPhones = $scope.phoneNumbers.filter(function (p) {
      const matchesNumber = p.number.toLowerCase().includes(term);
      const matchesDevice =
        !selectedDevice || (p.deviceName && p.deviceName.toLowerCase() === selectedDevice);
      return matchesNumber && matchesDevice;
    });
  };

  $scope.openModal = function (phone = null) {
    const modalInstance = $uibModal.open({
      templateUrl: "phoneModal.html",
      controller: "PhoneModalController",
      resolve: {
        phone: () => angular.copy(phone),
        devices: () => angular.copy($scope.devices)
      }
    });

    modalInstance.result.then(function () {
      $scope.successMessage = phone ? "Phone number updated successfully." : "Phone number added successfully.";
      $timeout(() => $scope.successMessage = "", 3000);
      $scope.loadPhones();
    });
  };

  $scope.deletePhone = function (phone) {
    if (!phone || !phone.id) return;
    $http.delete(phoneUrl + "/" + phone.id)
      .then(() => {
        $scope.successMessage = "Phone number deleted successfully.";
        $timeout(() => $scope.successMessage = "", 3000);
        $scope.loadPhones();
      })
      .catch(function (error) {
        if (error.data && typeof error.data === "string") {
          $scope.successMessage = error.data; 
        } else if (error.data && error.data.Message) {
          $scope.successMessage = error.data.Message; 
        } else {
          $scope.successMessage = "Error deleting phone number.";
        }
        $timeout(() => $scope.successMessage = "", 4000);
      });
  };

  $scope.loadPhones();
  $scope.loadDevices();
});

app.controller("PhoneModalController", function ($scope, $http, $uibModalInstance, phone, devices) {
  const phoneUrl = "http://localhost:44313/api/phonenumbers";
  $scope.devices = devices;
  $scope.modalTitle = phone ? "Edit Phone Number" : "Add Phone Number";

  $scope.formData = phone || { clientId: null, number: "", deviceId: null };
  $scope.error = "";

  $scope.savePhone = function () {
    $scope.error = "";

    if (!$scope.formData.clientId || !$scope.formData.number.trim()) {
      $scope.error = "Client ID and Phone Number are required.";
      return;
    }
    if (!/^\d{8,15}$/.test($scope.formData.number)) {
      $scope.error = "Phone number must be digits only and 8–15 digits long.";
      return;
    }

    const method = phone ? "put" : "post";
    const url = phone ? phoneUrl + "/" + phone.id : phoneUrl;

    $http[method](url, $scope.formData)
      .then(() => { $uibModalInstance.close(); })
      .catch(function (error) {
        if (error.data && typeof error.data === "string") {
          $scope.error = error.data;
        } else {
          $scope.error = "Unexpected error occurred.";
        }
      });
  };

  $scope.cancel = function () {
    $uibModalInstance.dismiss("cancel");
  };
});
