#!/usr/bin/env bash
set -uo pipefail
failed=0

fail() {
  echo "::error::$1"
  failed=1
}

(cd docs/database && sha256sum --check pdm_nhatrangrailticket.sql.sha256) || fail "PDM đã khóa nhưng bị thay đổi."

migrations=$(git ls-files 'src/*/Migrations/*.cs' | grep -cvE '\.Designer\.cs$|ModelSnapshot\.cs$')
[ "$migrations" -eq 1 ] || fail "Chỉ được có một migration InitialCreate, đang có $migrations."

forbidden=$(git ls-files | grep -E '(^|/)\.env$|(^|/)\.env\.[^/]*$|^setup/|\.(pfx|p12|pem|key|mdf|ldf|bak)$' | grep -vE '(^|/)\.env\.example$')
[ -z "$forbidden" ] || fail "File không được commit: $forbidden"

secret_pattern='gh[pousr]_[A-Za-z0-9]{36}|github_pat_[A-Za-z0-9_]{20,}|AKIA[0-9A-Z]{16}|-----BEGIN [A-Z ]*PRIVATE KEY-----|[Pp]assword=[^<$"; ]+'
leaks=$(git grep -nIE -e "$secret_pattern" -- . ':!.github/scripts/check-repository.sh' | cut -d: -f1,2)
[ -z "$leaks" ] || fail "Có thể lộ mật khẩu hoặc token tại: $leaks"

if [ -n "${PR_TITLE:-}" ]; then
  printf '%s\n' "$PR_TITLE" | grep -qE '^(feat|fix|refactor|test|docs|chore|db)(\([^)]+\))?: .+' \
    || fail "Tiêu đề PR phải theo Conventional Commits, ví dụ: feat: giữ chỗ 10 phút"
fi

exit "$failed"
