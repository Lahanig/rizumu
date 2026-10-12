#!/bin/bash
cd "$(dirname "$0")"

cd ../artifacts/linux-x64/native/publish/rizumu/release_linux-x64

# if [ -f "libraylib.so" ]; then
#   rm "libraylib.so"
# fi

#LD_LIBRARY_PATH=. ./rizumu

./rizumu
