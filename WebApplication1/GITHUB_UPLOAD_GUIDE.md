# GitHub Upload Guide for Maintenance Portal

This guide provides step-by-step instructions to upload the Maintenance Portal project to GitHub.

## Prerequisites

Before you begin, ensure you have:
- A GitHub account (create one at https://github.com)
- Git installed on your machine
- GitHub CLI (optional, for command line upload)

## Option 1: Using GitHub CLI (Recommended)

### Step 1: Install GitHub CLI
```bash
# macOS
brew install gh

# Linux
sudo apt install gh

# Or download from: https://cli.github.com/
```

### Step 2: Authenticate with GitHub
```bash
gh auth login
```
Follow the prompts to authenticate with your GitHub account.

### Step 3: Create Repository on GitHub
```bash
# Create a new repository
gh repo create maintenance-portal --public --description "Maintenance Service Query Web Application with ASP.NET Core, MySQL, and Telegram Integration"

# Or create it manually on GitHub website
```

### Step 4: Push to GitHub
```bash
# Initialize git repository
git init

# Add all files
git add .

# Commit changes
git commit -m "Initial commit: Maintenance Portal with ASP.NET Core, MySQL, and Telegram Integration"

# Add remote origin
git remote add origin https://github.com/YOUR_USERNAME/maintenance-portal.git

# Push to GitHub
git branch -M main
git push -u origin main
```

## Option 2: Using Git (Traditional Method)

### Step 1: Create Repository on GitHub
1. Go to https://github.com and sign in
2. Click the "+" button in the top right corner
3. Select "New repository"
4. Fill in the details:
   - Repository name: `maintenance-portal`
   - Description: "Maintenance Service Query Web Application with ASP.NET Core, MySQL, and Telegram Integration"
   - Public/Private: Choose based on preference
   - Do NOT initialize with README (we'll create one)
5. Click "Create repository"

### Step 2: Initialize Git Locally
```bash
# Navigate to project directory
cd "/Users/abdulsami/Desktop/Maintenance Web app/WebApplication1"

# Initialize git repository
git init

# Create main branch
git branch -M main
```

### Step 3: Configure Git (First Time Setup)
```bash
# Set your name
git config user.name "Your Name"

# Set your email
git config user.email "your.email@example.com"
```

### Step 4: Stage and Commit Files
```bash
# Add all files to staging
git add .

# Verify staged files
git status

# Commit the changes
git commit -m "Initial commit: Maintenance Portal with ASP.NET Core, MySQL, and Telegram Integration"
```

### Step 5: Add Remote and Push
```bash
# Add remote origin (replace YOUR_USERNAME with your GitHub username)
git remote add origin https://github.com/YOUR_USERNAME/maintenance-portal.git

# Push to GitHub
git push -u origin main
```

### Step 6: Enter Credentials
When prompted, enter your GitHub username and personal access token (not your password).

To create a personal access token:
1. Go to GitHub Settings → Developer settings → Personal access tokens
2. Generate new token (classic)
3. Select scopes: `repo`
4. Copy the token and use it as your password

## Option 3: Using Visual Studio Code

### Step 1: Install GitHub Extension
1. Open VS Code
2. Go to Extensions (Ctrl+Shift+X)
3. Search for "GitHub Pull Requests and Issues"
4. Install the extension

### Step 2: Sign in to GitHub
1. Click the GitHub icon in the left sidebar
2. Sign in with your GitHub account

### Step 3: Publish to GitHub
1. Click the Source Control icon (Ctrl+Shift+G)
2. Click "Publish to GitHub"
3. Follow the prompts to create and publish the repository

## Post-Upload Steps

### 1. Add Repository Description
On your GitHub repository page:
1. Click "Edit" next to the repository name
2. Add a detailed description
3. Add topics: `aspnet-core`, `mysql`, `maintenance`, `web-api`, `telegram`

### 2. Set Up Branch Protection (Optional)
1. Go to Settings → Branches
2. Add rule for `main` branch
3. Require pull request reviews
4. Require status checks (for CI/CD)

### 3. Enable Issues
1. Go to Settings → Features
2. Ensure Issues is enabled
3. Create issue templates

## Updating Your Repository

### Make Changes
```bash
# Pull latest changes first
git pull origin main

# Make your changes
# ...

# Stage changes
git add .

# Commit
git commit -m "Description of changes"

# Push
git push origin main
```

### Pull Updates from Team Members
```bash
git pull origin main
```

## Project Structure Verification

After uploading, verify your repository structure:
```
maintenance-portal/
├── Backend/
│   ├── WebApplication1.Api/
│   └── WebApplication1.Tests/
├── Frontend/
│   ├── css/
│   ├── js/
│   ├── pages/
│   └── tests/
├── Documentation/
├── .gitignore
├── README.md
└── TODO.md
```

## Troubleshooting

### Error: Permission Denied
- Check your GitHub credentials
- Ensure repository exists
- Verify you have push access

### Error: Remote Already Exists
```bash
git remote remove origin
git remote add origin YOUR_REPO_URL
```

### Error: Large Files
- The .gitignore file should prevent large files
- If needed, use Git LFS:
```bash
git lfs install
git lfs track "*.zip"
git add .gitattributes
```

## Security Notes

⚠️ **Important:**
- Never commit sensitive data (passwords, API keys)
- Use environment variables for secrets
- The `.gitignore` file protects sensitive files
- Review your commits before pushing

## Next Steps After Upload

1. ⭐ Star your repository
2. 📝 Update README with your specific details
3. 🐛 Create issues for bugs and features
4. 🔀 Set up branch protection rules
5. ⚙️ Configure GitHub Actions for CI/CD
6. 📖 Add wiki documentation

## Useful Git Commands

```bash
# Check status
git status

# View commit history
git log --oneline

# Create new branch
git checkout -b feature-branch

# Switch branch
git checkout main

# Merge branch
git merge feature-branch

# Undo last commit
git reset --soft HEAD~1

# Revert file to last commit
git checkout -- filename
```

## Getting Help

- GitHub Docs: https://docs.github.com
- Git Cheat Sheet: https://education.github.com/git-cheat-sheet-education.pdf

