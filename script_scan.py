import os
import re
root = r'c:\soft\Cocos\Vampire-Survivors\Assets\Scripts'
regex_comment = re.compile(r'//(.*)')
regex_string = re.compile(r'"([^"\\]*(?:\\.[^"\\]*)*)"')
comment_entries = []
string_entries = []
for dirpath, _, filenames in os.walk(root):
    if 'TextMesh Pro' in dirpath:
        continue
    for fname in filenames:
        if not fname.endswith('.cs'):
            continue
        path = os.path.join(dirpath, fname)
        with open(path, 'r', encoding='utf-8', errors='ignore') as f:
            for lineno, line in enumerate(f, 1):
                m = regex_comment.search(line)
                if m:
                    comment_entries.append((path, lineno, m.group(1).strip()))
                for s in regex_string.findall(line):
                    if any(c.isalpha() for c in s) and not s.startswith('http'):
                        string_entries.append((path, lineno, s))
print('COMMENTS', len(comment_entries))
print('STRINGS', len(string_entries))
for path, lineno, text in comment_entries:
    print(f'C|{path}|{lineno}|{text}')
for path, lineno, text in string_entries:
    print(f'S|{path}|{lineno}|{text}')
