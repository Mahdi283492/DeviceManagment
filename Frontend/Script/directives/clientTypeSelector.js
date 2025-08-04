app.directive("clientTypeSelector", function () {
  return {
    restrict: "E",
    scope: {
      selectedType: "="
    },
    template: `
      <select class="form-control" ng-model="selectedType">
        <option value="0">Individual</option>
        <option value="1">Organization</option>
      </select>
    `
  };
});
