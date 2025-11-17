pipeline {
	agent any
	stages {
		stage('Checkout') {
			steps{
				checkout scm
			}
		}
		stage('Build') {
			steps{
				bat 'dotnet restore'
				bat 'dotnet build'
			}
		}
		stage('Tests') {
			steps{
				bat 'dotnet test'
			}
		}
	}
	post {
		always {
			cleanWs()
		}
	}
}