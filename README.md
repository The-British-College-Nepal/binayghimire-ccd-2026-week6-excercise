# ☁️ CCD Week 6 Interactive Lab: Developing WCF C# Services & Client on AWS Elastic Beanstalk
**Cloud Computing Development (CRN 17561) · Level 6**  
**The British College Nepal (Leeds Beckett University) · Sudan Pudasaini**

```
Progress: [██████░░░░░░░░░░░░] Step 1 of 3 (In Progress)
```

---

> [!IMPORTANT]
> ### 🏷️ Repository Creation & Naming Convention
> Before writing any code, create your own copy of this lab repository:
> 1. Click the green **"Use this template"** ➡️ **"Create a new repository"** button at the top right of this page.
> 2. **Owner:** Select **`The-British-College-Nepal`** (or your own GitHub account).
> 3. **Repository Name:** You **MUST** follow this exact naming format:
>    ```text
>    <your-name>-ccd-2026-week6-exercise
>    ```
>    * ✅ **Correct:** `sudan-ccd-2026-week6-exercise`, `aakansha-ccd-2026-week6-exercise`
>    * ❌ **Incorrect:** `week6`, `wcf-lab`, `my-repo`
> 4. **Visibility:** Select **Public** and click **"Create repository"**.
> 5. Clone your new repository:
>    ```bash
>    git clone https://github.com/The-British-College-Nepal/<your-name>-ccd-2026-week6-exercise.git
>    cd <your-name>-ccd-2026-week6-exercise
>    ```

---

## 🎯 Lab Overview
In this cross-platform PaaS lab (**macOS, Windows, Linux — no Visual Studio required**), you will extend a **`.NET 8 + CoreWCF`** SOAP Web Service, update a C# Console Client, and deploy the service to **AWS Elastic Beanstalk**.

Just like GitHub Skills:
1. Work in a feature branch (`./start_exercise.sh`).
2. Test locally with `dotnet test`.
3. Merge into `main` and push to GitHub.
4. GitHub Actions evaluates your code and **automatically unlocks Step 2!**

---

## 📝 Step 1: Implement Extended WCF Operations (`Power` & `SquareRoot`)

Open [`ServiceCalc/IService1.cs`](ServiceCalc/IService1.cs) and [`ServiceCalc/Service1.cs`](ServiceCalc/Service1.cs).

### Your Step 1 Tasks:
1. Notice `[ServiceContract]` and `[OperationContract]` already expose `Add`, `Subtract`, `Multiply`, `Divide`, `Power`, and `SquareRoot`.
2. In [`ServiceCalc/Service1.cs`](ServiceCalc/Service1.cs), implement:
   * `Power(double baseNum, double exponent)` → return `Math.Pow(baseNum, exponent)`.
   * `SquareRoot(double n)` → if `n < 0`, throw `new FaultException("Cannot compute square root of a negative number.");` otherwise return `Math.Sqrt(n)`.
3. **Run Step 1 tests locally:**
   ```bash
   dotnet test --filter FullyQualifiedName~Step1ContractTests
   ```
4. **Commit, Merge to `main` & Push:**
   ```bash
   git add ServiceCalc/Service1.cs
   git commit -m "feat(step1): implement Power and SquareRoot WCF operations"
   git checkout main
   git merge feature/step1-wcf-service
   git push origin main
   ```
5. Check **Actions** on GitHub. When green, run `git pull origin main` to unlock **Step 2**!
