# This directory contains TLS/SSL certificates for HTTPS in Docker.
# It is mounted as a read-only volume into the API container at /https.
#
# To generate a development certificate, run:
#
#   dotnet dev-certs https -ep ./certs/aspnetapp.pfx -p YourPassword --trust
#
# Then set in .env:
#   CERT_PATH=/https/aspnetapp.pfx
#   CERT_PASSWORD=YourPassword
#   API_PROTOCOL=https   (or both)
#
# IMPORTANT: never commit .pfx files to Git.
# .pfx and .pem files are excluded via .gitignore.
