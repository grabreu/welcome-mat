terraform {
  required_version = "~> 1.17"

  backend "azurerm" {
    storage_account_name = "stgrabreutfstateprdbrs"
    container_name       = "tfstate"
    key                  = "welcome-mat-prd.tfstate"
    use_azuread_auth     = true
    use_cli              = true
  }

  required_providers {
    azurerm = {
      source  = "hashicorp/azurerm"
      version = "~> 5.0"
    }
    azapi = {
      source  = "Azure/azapi"
      version = "~> 2.0"
    }
    cloudflare = {
      source  = "cloudflare/cloudflare"
      version = "~> 5.0"
    }
  }
}

provider "azurerm" {
  features {}
}

provider "azapi" {}

provider "cloudflare" {}
