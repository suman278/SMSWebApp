pipeline
{
    agent any

    environment {
        DOTNET_CLI_HOME = "C:\\Program Files\\dotnet"
    }

    stages {
        // First stage: Checkout the source code from the repository
        stage('Checkout') {
            steps {
                checkout scm
            }
        }
        // Second stage: Build the .NET application
        stage('Build') {
            steps {
                script {
                    // Restore dependencies
                    bat 'dotnet restore StudentManagementWebApp.csproj'
                    // Build the solution
                    bat 'dotnet build StudentManagementWebApp.csproj'
                }
            }
        }
        // Third stage: Run tests for the .NET application
        stage('Test') {
            steps {
                script {
                    bat 'dotnet test --no-restore --configuration Release StudentManagementWebApp.csproj'
                }
            }
        }

        stage('Publish') {
            steps {
                script {
                    // Publish the application to a specified output directory
                    bat 'dotnet publish --no-restore --configuration Release --output .\\publish'
                }
            }
        }

        stage('Run Published Application') {
    steps {
        bat '''
            cd publish
            start "StudentManagementWebApp.dll" dotnet StudentManagementWebApp.dll --urls http://localhost:5000
        '''
    }
}
    }
        post {
        always {
            echo 'Pipeline execution completed'
        }

        success {
            echo 'Build completed successfully!'
        }

        failure {
            echo 'Build failed. Please check Jenkins console output.'
        }

        cleanup {
            echo 'Performing cleanup'
        }
    }
    
}
