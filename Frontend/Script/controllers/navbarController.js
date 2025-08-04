app.controller('NavbarController', function($scope) {
    $scope.username = localStorage.getItem("username") || "Guest";

    $scope.logout = function() {
        localStorage.removeItem("loggedIn");
        localStorage.removeItem("username");
        window.location.href = "Login.html";
    };
});
