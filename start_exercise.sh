#!/usr/bin/env bash
set -e

echo "============================================================"
echo "🚀 Welcome to CCD Week 6: WCF C# on AWS Elastic Beanstalk!"
echo "   Cloud Computing Development (CRN 17561) · Level 6"
echo "============================================================"

CURRENT_BRANCH=$(git rev-parse --abbrev-ref HEAD 2>/dev/null || echo "unknown")
if [ "$CURRENT_BRANCH" = "main" ]; then
  git checkout -b feature/step1-wcf-service
  echo "✅ Created and switched to branch: feature/step1-wcf-service"
else
  echo "ℹ️  Currently on branch: $CURRENT_BRANCH"
fi

if command -v dotnet >/dev/null 2>&1; then
  echo "🛠️  Running baseline build check..."
  dotnet build WcfCalc.sln
fi

echo "👉 Open README.md and follow Step 1 instructions!"
