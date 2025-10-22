AUTH_TOKEN="eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJVc2VySWQiOiJjOThmYmY1OS02NWVjLTRhMGEtYTZhMS1mMmJmNjRiZTg5YTYiLCJ1bmlxdWVfbmFtZSI6InRoZXRlY2hqZEBnbWFpbC5jb20iLCJlbWFpbCI6InRoZXRlY2hqZEBnbWFpbC5jb20iLCJuYmYiOjE3NDkwNzY3OTIsImV4cCI6MTc0OTA4MDM5MiwiaWF0IjoxNzQ5MDc2NzkyLCJpc3MiOiJodHRwOi8vZXZleGlhbi1hcGktZW52LmViYS1tN2h6NXB1ei51cy1lYXN0LTIuZWxhc3RpY2JlYW5zdGFsay5jb20iLCJhdWQiOiJodHRwOi8vZXZleGlhbi1hcGktZW52LmViYS1tN2h6NXB1ei51cy1lYXN0LTIuZWxhc3RpY2JlYW5zdGFsay5jb20vYXBpIn0.QVomfSUCdkE5VQUbufewhGuz_bzIrx0gIw68RNgmuE0"
API_URL="https://api.evexian.com/api/record/create"
RAPIDAPI_KEY="f18818fa2bmsh56c212197fe0318p186cbcjsn3c9ffd6899a9"


# curl -X GET "https://bing-video-search1.p.rapidapi.com/videos/search?q=cars&count=50" \
#   -H "Content-Type: application/json" \
#   -H "X-RapidAPI-Host: bing-video-search1.p.rapidapi.com" \
#   -H "X-RapidAPI-Key: $RAPIDAPI_KEY"

# export API_URL="https://api.evexian.com/api/auth/register"

# curl -X POST $API_URL -H "Content-Type: application/json" -d '{
#   "username": "stuntrocky",
#   "email": "stuntrocky@gmail.com",
#   "walletAddress": "0xROCKY987654321",
#   "password": "Password123!",
#   "confirmPassword": "Password123!"
# }'

# curl -X POST $API_URL -H "Content-Type: application/json" -d '{
#   "username": "jorabrams64",
#   "email": "jorabrams64@gmail.com",
#   "walletAddress": "0xJORABRAMS001122",
#   "password": "Password123!",
#   "confirmPassword": "Password123!"
# }'

# curl -X POST $API_URL -H "Content-Type: application/json" -d '{
#   "username": "acebalalex",
#   "email": "acebalalex@gmail.com",
#   "walletAddress": "0xALEXACEBAL7788",
#   "password": "Password123!",
#   "confirmPassword": "Password123!"
# }'

# curl -X POST $API_URL -H "Content-Type: application/json" -d '{
#   "username": "silviachuck",
#   "email": "silvia_chuck@sbcglobal.net",
#   "walletAddress": "0xIRMAACEVEDO5544",
#   "password": "Password123!",
#   "confirmPassword": "Password123!"
# }'


curl --request GET \
	--url 'https://instagram-scrapper-posts-reels-stories-downloader.p.rapidapi.com/hashtag_search_by_query?hashtag=fyp' \
	--header 'x-rapidapi-host: instagram-scrapper-posts-reels-stories-downloader.p.rapidapi.com' \
	--header 'x-rapidapi-key: f18818fa2bmsh56c212197fe0318p186cbcjsn3c9ffd6899a9' \
  --header 'content-type: application/json'