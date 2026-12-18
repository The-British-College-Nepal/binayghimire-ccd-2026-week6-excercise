#!/usr/bin/env bash
set -e

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
REPO_ROOT="$(cd "$SCRIPT_DIR/../.." && pwd)"
STEP_FILE="$REPO_ROOT/.github/current_step.txt"
STEPS_DIR="$REPO_ROOT/.github/steps"
README_FILE="$REPO_ROOT/README.md"

cd "$REPO_ROOT"

CURRENT_STEP="1"
if [ -f "$STEP_FILE" ]; then
  CURRENT_STEP=$(tr -d '[:space:]' < "$STEP_FILE")
fi

BRANCH_NAME="${GITHUB_REF_NAME:-$(git rev-parse --abbrev-ref HEAD 2>/dev/null || echo main)}"

echo "============================================================"
echo "🤖 CCD Week 6 Evaluator — WCF C# on AWS Elastic Beanstalk"
echo "   Current Step: $CURRENT_STEP | Branch: $BRANCH_NAME"
echo "============================================================"

ADVANCED=false
NEXT_STEP=""

if [ "$CURRENT_STEP" = "1" ]; then
  echo "🔍 Evaluating Step 1: WCF Service Contract & Operations..."
  if dotnet test WcfCalc.sln --filter "FullyQualifiedName~Step1ContractTests"; then
    echo "✅ Step 1 tests passed!"
    if [ "$BRANCH_NAME" = "main" ]; then
      echo "2" > "$STEP_FILE"
      cp "$STEPS_DIR/step-2.md" "$README_FILE"
      ADVANCED=true
      NEXT_STEP="Step 2: Update WCF Console Client"
    else
      echo "ℹ️  Passed on branch '$BRANCH_NAME'. Merge into 'main' and push to unlock Step 2."
    fi
  else
    echo "❌ Step 1 tests failed. Implement Power and SquareRoot in ServiceCalc/Service1.cs."
    exit 1
  fi

elif [ "$CURRENT_STEP" = "2" ]; then
  echo "🔍 Evaluating Step 2: Full Service Tests & ClientCalc..."
  if dotnet test WcfCalc.sln && dotnet build ClientCalc/ClientCalc.csproj; then
    if ! grep -q "Power" ClientCalc/Program.cs || ! grep -q "SquareRoot" ClientCalc/Program.cs; then
      echo "❌ ClientCalc/Program.cs must call both client.Power(...) and client.SquareRoot(...)."
      exit 1
    fi
    echo "✅ Step 2 checks passed!"
    if [ "$BRANCH_NAME" = "main" ]; then
      echo "3" > "$STEP_FILE"
      cp "$STEPS_DIR/step-3.md" "$README_FILE"
      ADVANCED=true
      NEXT_STEP="Step 3: Deploy to AWS Elastic Beanstalk"
    else
      echo "ℹ️  Passed on branch '$BRANCH_NAME'. Merge into 'main' and push to unlock Step 3."
    fi
  else
    echo "❌ Step 2 tests or ClientCalc build failed."
    exit 1
  fi

elif [ "$CURRENT_STEP" = "3" ]; then
  echo "🔍 Evaluating Step 3: AWS Deployment Evidence..."
  dotnet test WcfCalc.sln
  dotnet build ClientCalc/ClientCalc.csproj
  if [ ! -f "AWS_DEPLOYMENT.md" ] || grep -qi "TODO" AWS_DEPLOYMENT.md; then
    echo "❌ Please replace all TODO placeholders in AWS_DEPLOYMENT.md with your live AWS details and reflection."
    exit 1
  fi
  if [ "$(wc -l < AWS_DEPLOYMENT.md)" -lt 12 ]; then
    echo "❌ AWS_DEPLOYMENT.md looks incomplete."
    exit 1
  fi
  echo "✅ Step 3 verified!"
  if [ "$BRANCH_NAME" = "main" ]; then
    echo "completed" > "$STEP_FILE"
    cp "$STEPS_DIR/completed.md" "$README_FILE"
    ADVANCED=true
    NEXT_STEP="Exercise Completed"
  fi

else
  echo "🎉 Lab already completed. Running full verification..."
  dotnet test WcfCalc.sln
  dotnet build ClientCalc/ClientCalc.csproj
fi

if [ "$ADVANCED" = "true" ]; then
  git config user.name "github-actions[bot]"
  git config user.email "github-actions[bot]@users.noreply.github.com"
  git add "$README_FILE" "$STEP_FILE"
  git commit -m "🤖 [CCD Lab] Advance to $NEXT_STEP [skip ci]"
  git push origin main
  echo "✅ Advanced to: $NEXT_STEP"
fi
