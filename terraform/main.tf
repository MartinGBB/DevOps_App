provider "aws" {
  region = "us-east-1"
}

resource "aws_instance" "example" {
  ami           = "ami-007855ac798b5175e" # Ubuntu 22.04 LTS
  instance_type = "t3.micro"

  # Nome da chave SSH que você criou na AWS
  key_name      = "my-key-devops" 

  tags = {
    Name = "terraform-discount-app"
  }
}
