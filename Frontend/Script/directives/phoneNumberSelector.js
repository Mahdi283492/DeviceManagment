app.directive("phoneNumberSelector", function () {
  return {
    restrict: "E",
    scope: {
      selectedPhoneNumber: "=",
      phoneNumbers: "="
    },
    template: `
      <select class="form-control" ng-model="selectedPhoneNumber">
        <option value="">All Phone Numbers</option>
        <option ng-repeat="p in phoneNumbers" value="{{p}}">
          {{p}}
        </option>
      </select>
    `
  };
});
