1) Prereqs (Windows + VS Code)

Install these (if you don’t already have them):

.NET SDK (use .NET 8)

AWS CLI

Amazon.Lambda.Tools (dotnet global tool)

Run:

dotnet --version
aws --version

Run:
aws --configure and configure aws secret and key


Install Lambda tooling:

dotnet tool install -g Amazon.Lambda.Tools
dotnet tool update -g Amazon.Lambda.Tools

Confirm it’s available:

dotnet lambda --help

Install AWS SAM serverless Application Model - 
https://docs.aws.amazon.com/serverless-application-model/latest/developerguide/install-sam-cli.html
---------------------------------------------------------------------------------------------------------------------------------------
2) Create the Lambda project

In a folder where you keep code:

mkdir SyncPortalEntitlements
cd SyncPortalEntitlements
dotnet new lambda.EmptyFunction --name SyncPortalEntitlements
code .


This creates a minimal Lambda function project.
---------------------------------------------------------------------------------------------------------------------------------------

3) Deploy using SAM
sam build
sam deploy --config-env dev --resolve-s3
sam deploy --config-env prod --resolve-s3

This will produce lambda - sync-portal-entitlements-dev

---------------------------------------------------------------------------------------------------------------------------------------

