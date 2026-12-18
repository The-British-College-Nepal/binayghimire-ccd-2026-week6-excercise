# ☁️ CCD Week 6 Interactive Lab: Developing WCF C# Services & Client on AWS Elastic Beanstalk
**Cloud Computing Development (CRN 17561) · Level 6**  
**The British College Nepal (Leeds Beckett University) · Sudan Pudasaini**

```
Progress: [████████████░░░░░░] Step 2 of 3 (In Progress)
```

---

## 🎉 Step 1 Complete! Now Update & Test Your WCF Client (`ClientCalc`)

Your `Service1` WCF operations passed automated testing! Now you will update the console client so it calls your new `Power` and `SquareRoot` operations against the running SOAP service.

---

## 📝 Step 2: Update `ClientCalc/Program.cs` & Verify End-to-End Locally

1. Create a Step 2 branch:
   ```bash
   git pull origin main
   git checkout -b feature/step2-wcf-client
   ```
2. Open [`ClientCalc/Program.cs`](ClientCalc/Program.cs) and replace the `// TODO (Step 2)` comment so your client calls `client.Power(value1, value2)` and `client.SquareRoot(value1)` and prints both results.
3. Verify the full test suite and client build locally:
   ```bash
   dotnet test
   dotnet build ClientCalc/ClientCalc.csproj
   ```
4. **Live Local Smoke Test (two terminals):**
   * Terminal 1: `dotnet run --project ServiceCalc` (check `http://localhost:5000/` and `http://localhost:5000/Service1.svc?wsdl`).
   * Terminal 2: `dotnet run --project ClientCalc` (press Enter for default URL, enter `9` and `2`).
5. **Commit, Merge to `main` & Push:**
   ```bash
   git add ClientCalc/Program.cs
   git commit -m "feat(step2): call Power and SquareRoot in WCF console client"
   git checkout main
   git merge feature/step2-wcf-client
   git push origin main
   ```
6. Wait for GitHub Actions to pass, then run `git pull origin main` to unlock **Step 3 (AWS Elastic Beanstalk Deployment)**!
