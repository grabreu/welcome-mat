terraform {
  required_version = "~> 1.17"

  cloud {
    organization = "grabreu"

    workspaces {
      name = "welcome-mat-prd"
    }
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
