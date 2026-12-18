# ☁️ CCD Week 6 Interactive Lab: Developing WCF C# Services & Client on AWS Elastic Beanstalk
**Cloud Computing Development (CRN 17561) · Level 6**  
**The British College Nepal (Leeds Beckett University) · Sudan Pudasaini**

```
Progress: [██████████████████] Step 3 of 3 (Final Step)
```

---

## 🚀 Step 3: Deploy Your WCF Service to AWS Elastic Beanstalk (PaaS)

Your WCF service and C# client work locally. Now publish and deploy `ServiceCalc` to **AWS Elastic Beanstalk** (100% AWS PaaS, no Visual Studio needed).

### 1. Publish & Zip `ServiceCalc`
* **macOS / Linux:**
  ```bash
  rm -rf publish servicecalc-eb.zip
  dotnet publish ServiceCalc/ServiceCalc.csproj -c Release -o publish
  cd publish && zip -r ../servicecalc-eb.zip . && cd ..
  ```
* **Windows (PowerShell):**
  ```powershell
  Remove-Item -Recurse -Force publish, servicecalc-eb.zip -ErrorAction SilentlyContinue
  dotnet publish ServiceCalc/ServiceCalc.csproj -c Release -o publish
  Compress-Archive -Path publish\* -DestinationPath servicecalc-eb.zip
  ```
*(Confirm `Procfile` and `ServiceCalc.dll` are at the top level of `servicecalc-eb.zip`.)*

### 2. Deploy in AWS Console
1. Open **AWS Console → Elastic Beanstalk → Create application / environment**.
2. **Environment tier:** `Web server environment` · **Presets:** `Single instance (free tier eligible)`.
3. **Platform:** `.NET Core on Linux` → `.NET 8 running on 64bit Amazon Linux 2023`.
4. **Application code:** Upload `servicecalc-eb.zip`.
5. Wait 3–5 minutes for **Health: Ok**, then open your Elastic Beanstalk URL (`http://<your-eb-domain>/` and `http://<your-eb-domain>/Service1.svc?wsdl`).
6. Run `dotnet run --project ClientCalc` and paste `http://<your-eb-domain>/Service1.svc` to test all 6 WCF operations live on AWS!
7. **Clean up:** In AWS Elastic Beanstalk Console, **Actions → Terminate environment** and delete the application.

### 3. Record Evidence & Push
1. Open [`AWS_DEPLOYMENT.md`](AWS_DEPLOYMENT.md) and replace **every `TODO`** with your real AWS region, Elastic Beanstalk URL, WSDL URL, cleanup confirmation, and answers.
2. Commit, merge, and push to `main`:
   ```bash
   git add AWS_DEPLOYMENT.md
   git commit -m "docs(step3): record Week 6 AWS Elastic Beanstalk deployment evidence"
   git push origin main
   ```
3. Run `git pull origin main` when Actions completes to receive your **Completion Badge**!
