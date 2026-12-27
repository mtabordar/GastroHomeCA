# Publishing GastroHomeCA to Your Internal Network

This guide will help you publish the GastroHomeCA website locally and expose it to your internal network.

## Option 1: Quick Method - Run with Network Binding (Recommended for Testing)

### Step 1: Build the Application

```bash
cd /home/marlont/Proyectos/GastroHomeCA

# Restore dependencies
dotnet restore

# Build the solution
dotnet build
```

### Step 2: Build the React Frontend

```bash
cd src/Web/ClientApp
npm install
npm run build
cd ../../..
```

### Step 3: Run with Network Access

You can run the Web project directly with network binding:

```bash
# Run on all network interfaces (0.0.0.0) on port 5083
dotnet run --project src/Web --urls "http://0.0.0.0:5083"
```

This will:
- Bind to all network interfaces (0.0.0.0)
- Make the app accessible from any device on your network
- Use HTTP (no HTTPS redirect in development mode)

### Step 4: Find Your Local IP Address

```bash
# Linux/Mac
hostname -I | awk '{print $1}'

# Or use ip route
ip route get 1 | awk '{print $7; exit}'
```

### Step 5: Access from Network

Other devices on your network can access:
- **Web App:** `http://YOUR_IP:5083`
- **API Docs:** `http://YOUR_IP:5083/scalar`

Example: `http://192.168.1.100:5083`

---

## Option 2: Production-Ready Deployment

### Step 1: Create a Production Build

```bash
cd /home/marlont/Proyectos/GastroHomeCA

# Set environment to Production
export ASPNETCORE_ENVIRONMENT=Production

# Restore and publish
dotnet publish src/Web -c Release -o ./publish

# Build React frontend
cd src/Web/ClientApp
npm install
npm run build
cd ../../..

# Copy built frontend to wwwroot
cp -r src/Web/ClientApp/dist/* publish/wwwroot/
```

### Step 2: Run the Published Application

```bash
cd publish

# Run on all network interfaces
ASPNETCORE_ENVIRONMENT=Production dotnet Web.dll --urls "http://0.0.0.0:5083"
```

### Step 3: Configure as a System Service (Optional)

Create a systemd service for automatic startup:

```bash
sudo nano /etc/systemd/system/gastrohomeca.service
```

Add this configuration:

```ini
[Unit]
Description=GastroHomeCA Web Application
After=network.target

[Service]
Type=notify
WorkingDirectory=/home/marlont/Proyectos/GastroHomeCA/publish
ExecStart=/usr/bin/dotnet /home/marlont/Proyectos/GastroHomeCA/publish/Web.dll --urls "http://0.0.0.0:5083"
Restart=always
RestartSec=10
KillSignal=SIGINT
SyslogIdentifier=gastrohomeca
Environment=ASPNETCORE_ENVIRONMENT=Production
User=marlont

[Install]
WantedBy=multi-user.target
```

Enable and start the service:

```bash
sudo systemctl daemon-reload
sudo systemctl enable gastrohomeca
sudo systemctl start gastrohomeca
sudo systemctl status gastrohomeca
```

---

## Option 3: Using Aspire (For Development with Dashboard)

If you want to use .NET Aspire orchestration:

```bash
cd /home/marlont/Proyectos/GastroHomeCA

# Run with Aspire
dotnet run --project src/AppHost
```

The Aspire dashboard will show all endpoints. Look for the "http" endpoint in the dashboard to find the network-accessible URL.

To expose Aspire services on the network, you may need to configure the launch settings or use environment variables:

```bash
# Set ASPNETCORE_URLS before running
export ASPNETCORE_URLS="http://0.0.0.0:5083"
dotnet run --project src/AppHost
```

---

## Firewall Configuration

If you have a firewall enabled, you need to allow the port:

### Ubuntu/Debian (UFW)

```bash
sudo ufw allow 5083/tcp
sudo ufw reload
```

### CentOS/RHEL (Firewalld)

```bash
sudo firewall-cmd --permanent --add-port=5083/tcp
sudo firewall-cmd --reload
```

### Check if port is open

```bash
# From another machine on the network
curl http://YOUR_IP:5083
```

---

## Configuration Notes

### Database

The application uses SQLite, which is file-based. The database file will be created at:
- `src/Web/Data/GastroHomeCA.db` (development)

For production, ensure the database file has proper permissions and is backed up regularly.

### CORS

The current configuration allows any origin (`AllowAnyOrigin()`). This is fine for internal network use, but for production you should restrict it:

Edit `src/Web/Program.cs`:
```csharp
app.UseCors(builder => 
    builder.WithOrigins("http://192.168.1.0/24")  // Your network range
        .AllowAnyMethod()
        .AllowAnyHeader());
```

### Environment Variables

You can override settings using environment variables:

```bash
# Set custom port
export ASPNETCORE_URLS="http://0.0.0.0:8080"

# Set environment
export ASPNETCORE_ENVIRONMENT=Production

# Run
dotnet run --project src/Web
```

---

## Troubleshooting

### Cannot access from other devices

1. **Check firewall**: Ensure port 5083 is open
2. **Check binding**: Verify the app is binding to 0.0.0.0, not localhost
3. **Check network**: Ensure devices are on the same network
4. **Test locally**: Try accessing http://localhost:5083 first

### Port already in use

```bash
# Find what's using the port
sudo lsof -i :5083

# Kill the process or use a different port
dotnet run --project src/Web --urls "http://0.0.0.0:5084"
```

### React app not loading

Make sure you built the frontend:
```bash
cd src/Web/ClientApp
npm install
npm run build
```

Then copy the build to wwwroot:
```bash
cp -r dist/* ../wwwroot/
```

---

## Quick Start Commands Summary

```bash
# Build everything
cd /home/marlont/Proyectos/GastroHomeCA
dotnet restore && dotnet build
cd src/Web/ClientApp && npm install && npm run build && cd ../../..

# Run on network
dotnet run --project src/Web --urls "http://0.0.0.0:5083"

# Find your IP
hostname -I | awk '{print $1}'

# Access from: http://YOUR_IP:5083
```

---

## Security Considerations for Internal Network

1. **HTTPS**: Consider setting up HTTPS with a self-signed certificate for better security
2. **Authentication**: Add authentication if the app handles sensitive data
3. **Database**: Ensure the SQLite database file has proper permissions
4. **Updates**: Regularly update dependencies and .NET runtime

For HTTPS setup, you can use:
```bash
# Generate self-signed certificate
dotnet dev-certs https --trust

# Run with HTTPS
dotnet run --project src/Web --urls "https://0.0.0.0:7091"
```

---

## Monitoring

To monitor the running application:

```bash
# Check logs (if running as service)
sudo journalctl -u gastrohomeca -f

# Check if process is running
ps aux | grep "Web.dll"

# Check port usage
netstat -tulpn | grep 5083
```

---

That's it! Your GastroHomeCA application should now be accessible from other devices on your internal network at `http://YOUR_IP:5083`.