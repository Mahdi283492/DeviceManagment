app.controller('LoginController', function($scope, $http) {
    $scope.login = { username: '', password: '' };
    $scope.message = '';
    $scope.success = false;

    $scope.doLogin = function() {
        if (!$scope.login.username || !$scope.login.password) {
            $scope.message = "Username and password are required.";
            $scope.success = false;
            return;
        }

        $http.post("http://localhost:44313/api/login", $scope.login)
            .then(function(response) {
                
                localStorage.setItem("loggedIn", "true");
                localStorage.setItem("username", $scope.login.username);

                $scope.message = response.data.message;
                $scope.success = true;

             
                setTimeout(function() {
                    window.location.href = "Client.html";
                }, 500);
            }, function(error) {
                if (error.status === 401) {
                    $scope.message = "Invalid username or password.";
                } else {
                    $scope.message = "Error logging in.";
                }
                $scope.success = false;
            });
    };
});
