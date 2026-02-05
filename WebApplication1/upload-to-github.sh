#!/bin/bash

# GitHub Upload Quick Start Script
# This script initializes git and prepares your repository for GitHub upload

echo "=========================================="
echo "Maintenance Portal - GitHub Quick Start"
echo "=========================================="
echo ""

# Colors
GREEN='\033[0;32m'
YELLOW='\033[1;33m'
NC='\033[0m'

# Function to print status
print_status() {
    echo -e "${GREEN}✓${NC} $1"
}

# Check if already initialized
if [ -d .git ]; then
    echo -e "${YELLOW}Git repository already initialized${NC}"
else
    echo "Step 1: Initializing git repository..."
    git init
    git branch -M main
    print_status "Git repository initialized"
fi

echo ""
echo "Step 2: Configuring git user..."
read -p "Enter your name: " user_name
read -p "Enter your email: " user_email

git config user.name "$user_name"
git config user.email "$user_email"
print_status "Git configured"

echo ""
echo "Step 3: Adding files to git..."
git add .
print_status "Files staged"

echo ""
echo "Step 4: Committing changes..."
read -p "Enter commit message (or press Enter for default): " commit_msg

if [ -z "$commit_msg" ]; then
    commit_msg="Initial commit: Maintenance Portal with ASP.NET Core, MySQL, and Telegram Integration"
fi

git commit -m "$commit_msg"
print_status "Changes committed"

echo ""
echo "=========================================="
echo "Next Steps:"
echo "=========================================="
echo ""
echo "1. Create a repository on GitHub:"
echo "   - Go to https://github.com/new"
echo "   - Repository name: maintenance-portal"
echo "   - Description: Maintenance Service Query Web Application"
echo "   - Public/Private: Choose"
echo "   - DO NOT check 'Add a README file'"
echo ""
echo "2. Push to GitHub (replace YOUR_USERNAME with your username):"
echo ""
echo "   git remote add origin https://github.com/YOUR_USERNAME/maintenance-portal.git"
echo "   git push -u origin main"
echo ""
echo "3. Enter your GitHub credentials when prompted"
echo "   (Use your password or personal access token)"
echo ""
echo "=========================================="
echo "Or use the GitHub CLI:"
echo "=========================================="
echo ""
echo "   gh repo create maintenance-portal --public"
echo "   git push -u origin main"
echo ""

