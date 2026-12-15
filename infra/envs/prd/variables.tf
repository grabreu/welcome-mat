variable "env" {
  type = string
}

variable "workload" {
  type = string
}

variable "location" {
  type = string
}

variable "location_short" {
  type = string
}

variable "allowed_ip_ranges" {
  type = list(string)
}
