#!/bin/bash

# Maintenance Portal - Test Runner Script
# This script runs all tests for the application

echo "=========================================="
echo "Maintenance Portal - Test Runner"
echo "=========================================="
echo ""

# Colors for output
RED='\033[0;31m'
GREEN='\033[0;32m'
YELLOW='\033[1;33m'
NC='\033[0m' # No Color

# Function to print status
print_status() {
    if [ $1 -eq 0 ]; then
        echo -e "${GREEN}✓${NC} $2"
    else
        echo -e "${RED}✗${NC} $2"
    fi
}

# Check if dotnet is installed
if ! command -v dotnet &> /dev/null; then
    echo -e "${RED}Error: .NET SDK is not installed${NC}"
    exit 1
fi

echo "Step 1: Restoring backend dependencies..."
echo "----------------------------------------"
cd Backend/WebApplication1.Api
dotnet restore
restore_status=$?
print_status $restore_status "Backend dependencies restored"
echo ""

echo "Step 2: Running Backend Unit Tests..."
echo "----------------------------------------"
cd ../WebApplication1.Tests
dotnet restore
dotnet test --verbosity normal --filter "FullyQualifiedName!~Integration"
test_status=$?
print_status $test_status "Backend unit tests completed"
echo ""

echo "Step 3: Running Backend Integration Tests..."
echo "----------------------------------------"
dotnet test --verbosity normal --filter "FullyQualifiedName~Integration"
integration_status=$?
print_status $integration_status "Backend integration tests completed"
echo ""

echo "Step 4: Checking Frontend E2E Setup..."
echo "----------------------------------------"
cd ../../Frontend/tests

# Check if npm is installed
if command -v npm &> /dev/null; then
    echo "npm is installed"
    
    # Check if playwright is installed
    if [ -d "node_modules" ]; then
        echo "Playwright dependencies found"
    else
        echo -e "${YELLOW}Note: Install playwright with 'npm install'${NC}"
    fi
else
    echo -e "${YELLOW}Note: npm not found, skipping E2E test setup${NC}"
fi
echo ""

echo "=========================================="
echo "Test Summary"
echo "=========================================="
echo ""

if [ $restore_status -eq 0 ] && [ $test_status -eq 0 ] && [ $integration_status -eq 0 ]; then
    echo -e "${GREEN}All tests passed!${NC}"
    exit 0
else
    echo -e "${RED}Some tests failed. Please check the output above.${NC}"
    exit 1
fi

