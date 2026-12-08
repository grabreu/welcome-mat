locals {
  suffix = "${var.env}-${var.location_short}"

  api_hostname = "api.${var.workload}.grabreu.dev"

  tags = {
    env      = var.env
    workload = var.workload
  }
}
