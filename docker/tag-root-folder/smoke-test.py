"""Exercise the packaged API against a disposable Sonarr container."""

import json
import subprocess
import sys
import time
import urllib.error
import urllib.request
import xml.etree.ElementTree as ET


def docker(*args):
    return subprocess.check_output(["docker", *args], text=True).strip()


def check_api(container):
    address = docker("port", container, "8989/tcp")
    for attempt in range(60):
        try:
            with urllib.request.urlopen(f"http://{address}/ping", timeout=2):
                break
        except (OSError, urllib.error.URLError):
            if attempt == 59:
                raise
            time.sleep(2)

    config = ET.fromstring(docker("exec", container, "cat", "/config/config.xml"))
    api_key = config.findtext("ApiKey")

    def request(method, path, body=None, expected=200):
        req = urllib.request.Request(
            f"http://{address}/api/v3/{path}",
            data=json.dumps(body).encode() if body is not None else None,
            headers={"X-Api-Key": api_key, "Content-Type": "application/json"},
            method=method,
        )
        try:
            response = urllib.request.urlopen(req, timeout=10)
        except urllib.error.HTTPError as error:
            response = error
        with response:
            payload = response.read()
            assert response.status == expected, (method, path, response.status, payload)
            return json.loads(payload) if payload else None

    docker("exec", container, "s6-setuidgid", "abc", "mkdir", "/test-media/virtual")
    root = request("POST", "rootfolder", {"path": "/test-media/virtual"}, 201)
    tag = request("POST", "tag", {"label": "virtual"}, 201)
    tag_path = f"tag/{tag['id']}"
    root_path = f"rootfolder/{root['id']}"

    request("PUT", tag_path, {"label": "virtual", "requiredRootFolderId": 99999}, 400)
    request("PUT", tag_path, {"label": "virtual", "requiredRootFolderId": root["id"]}, 202)
    request("PUT", tag_path, {"label": "virtual"}, 202)
    assert request("GET", tag_path)["requiredRootFolderId"] == root["id"]
    request("DELETE", root_path, expected=409)
    request("PUT", tag_path, {"label": "virtual", "requiredRootFolderId": 0}, 202)
    assert request("GET", tag_path).get("requiredRootFolderId") is None
    request("DELETE", root_path, expected=204)


if __name__ == "__main__":
    instance = docker(
        "run", "--rm", "--detach", "-p", "127.0.0.1::8989",
        "--tmpfs", "/test-media:mode=0777", sys.argv[1],
    )
    try:
        check_api(instance)
    except Exception:
        print(docker("logs", instance), file=sys.stderr)
        raise
    finally:
        docker("stop", instance)
