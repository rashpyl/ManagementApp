#!/bin/bash

# Название итогового файла
OUTPUT_FILE="all_code_combined.txt"

# Удаляем предыдущую версию, если она была
rm -f "$OUTPUT_FILE"

# Ищем все .cs-файлы (кроме obj/bin и миграций), объединяем их
find . \( -name "*.cs" -o -name "*.cshtml" \) \
  ! -path "./bin/*" ! -path "./obj/*" ! -path "*/Migrations/*" \
  -exec echo "==== {} ====" \; \
  -exec cat {} \; \
  -exec echo -e "\n\n" \; >> "$OUTPUT_FILE"

echo "✅ All C# code concatenated into: $OUTPUT_FILE"
