# Hello World — C# on Docker + Kubernetes

A minimal ASP.NET Core 8 app deployed as **2 pods** on Kubernetes, with a full GitHub Actions CI/CD pipeline.

## Project Structure

```
.
├── src/
│   ├── Program.cs          # Minimal API — GET / and GET /health
│   └── HelloWorld.csproj
├── k8s/
│   └── deployment.yaml     # Deployment (2 replicas) + LoadBalancer Service
├── .github/workflows/
│   └── ci-cd.yaml          # Build → Docker push → K8s deploy
└── Dockerfile              # Multi-stage build (sdk → aspnet runtime)
```

## GitHub Actions Pipeline

| Job | Trigger | What it does |
|-----|---------|-------------|
| **build** | every push/PR | `dotnet restore → build → test` |
| **docker** | push to `main` | Builds & pushes image to GHCR with `latest` + `sha-<commit>` tags |
| **deploy** | after docker | Applies `k8s/deployment.yaml`, waits for rollout, verifies 2 pods |

## Required GitHub Secrets

| Secret | Value |
|--------|-------|
| `KUBECONFIG_DATA` | `base64`-encoded kubeconfig for your cluster |

`GITHUB_TOKEN` is auto-provided by Actions (used for GHCR push).

## One-time Setup

### 1. Replace the image name in `k8s/deployment.yaml`
```
image: ghcr.io/<YOUR_GITHUB_USERNAME>/hello-world-csharp:latest
```

### 2. Add your kubeconfig secret
```bash
cat ~/.kube/config | base64 | pbcopy   # macOS — then paste into GitHub Secrets
```

## Run Locally

```bash
# Docker
docker build -t hello-world-csharp .
docker run -p 8080:8080 hello-world-csharp

minikube start --driver=docker
minikube service hello-world-svc

# Or plain dotnet
cd src && dotnet run
# → http://localhost:5000
```

## Deploy to Kubernetes manually

```bash
kubectl apply -f k8s/deployment.yaml
kubectl get pods -l app=hello-world   # should show 2/2 Running
kubectl get svc hello-world-svc       # grab the EXTERNAL-IP

```
