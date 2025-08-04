app.directive("deviceSelector", function () {
  return {
    restrict: "E",
    scope: {
      selectedDeviceId: "=",
      devices: "="
    },
    template: `
      <select class="form-control" ng-model="selectedDeviceId">
        <option value="">Select Device</option>
        <option ng-repeat="device in devices" value="{{device.id}}">{{device.name}}</option>
      </select>
    `
  };
});
