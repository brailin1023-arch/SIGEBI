$ErrorActionPreference = 'Stop'

function Decode-JwtPayload($token){
	$parts = $token -split '\.'
	if ($parts.Length -lt 2) { return $null }
	$payload = $parts[1]
	# Pad base64
	switch ($payload.Length % 4) {
		2 { $payload += '==' }
		3 { $payload += '=' }
		default { }
	}
	$bytes = [System.Convert]::FromBase64String($payload.Replace('-','+').Replace('_','/'))
	return [System.Text.Encoding]::UTF8.GetString($bytes)
}

$baseUrl = 'http://localhost:5136'
$client = New-Object System.Net.Http.HttpClient

# 1) Register
$registerUri = "$baseUrl/api/Auth/register"
$registerBody = @{FirstName='Auto';LastName='Test';UserName='autotest';Email='autotest+1@example.com';Password='Password123!'} | ConvertTo-Json
Write-Output "POST $registerUri"
$resp = $client.PostAsync($registerUri, [System.Net.Http.StringContent]::new($registerBody,[System.Text.Encoding]::UTF8,'application/json')).Result
$regStatus = [int]$resp.StatusCode
$regContent = $resp.Content.ReadAsStringAsync().Result
Write-Output "Register HTTP $regStatus"
Write-Output $regContent

# 2) Login
$loginUri = "$baseUrl/api/Auth/login"
$loginBody = @{email='autotest+1@example.com'; password='Password123!'} | ConvertTo-Json
Write-Output "POST $loginUri"
$resp2 = $client.PostAsync($loginUri, [System.Net.Http.StringContent]::new($loginBody,[System.Text.Encoding]::UTF8,'application/json')).Result
$loginStatus = [int]$resp2.StatusCode
$loginContent = $resp2.Content.ReadAsStringAsync().Result
Write-Output "Login HTTP $loginStatus"
Write-Output $loginContent

if ($loginStatus -eq 200) {
	try {
		$json = $loginContent | ConvertFrom-Json
		$token = $json.Token
		Write-Output "Token length: $($token.Length)"
		$payload = Decode-JwtPayload $token
		Write-Output "Decoded JWT payload:`n$payload"

		# 3) Call protected endpoint without token
		$bookUri = "$baseUrl/api/Book"
		Write-Output "GET $bookUri without token"
		$respNo = $client.GetAsync($bookUri).Result
		Write-Output "Status (no token): $([int]$respNo.StatusCode)"

		# 4) Call protected endpoint with token
		$client.DefaultRequestHeaders.Authorization = New-Object System.Net.Http.Headers.AuthenticationHeaderValue('Bearer',$token)
		Write-Output "GET $bookUri with token"
		$respYes = $client.GetAsync($bookUri).Result
		Write-Output "Status (with token): $([int]$respYes.StatusCode)"
		$bodyYes = $respYes.Content.ReadAsStringAsync().Result
		Write-Output $bodyYes
	} catch {
		Write-Output "Error decoding or calling protected endpoints: $_"
	}
} else {
	Write-Output "Login did not return 200; aborting token tests."
}

Write-Output "Done"
