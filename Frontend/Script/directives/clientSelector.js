app.directive("clientSelector", function () {
  return {
    restrict: "E",
    scope: {
      selectedClientId: "=",
      clients: "="
    },
    template: `
      <select class="form-control" ng-model="selectedClientId">
        <option value="">Select Client</option>
        <option ng-repeat="client in clients" value="{{client.id}}">
          {{client.name}} (ID: {{client.id}})
        </option>
      </select>
    `
  };
});
