import os
import re

directory = r'c:\Users\User\Desktop\Real_Estate-main\RealEstate_Dapper_UI\Views'
files = [
    'WhoWeAre/Index.cshtml',
    'Service/Index.cshtml',
    'Product/Index.cshtml',
    'PopularLocation/Index.cshtml',
    'Employee/Index.cshtml',
    'BottomGrid/Index.cshtml'
]

for file in files:
    path = os.path.join(directory, file)
    with open(path, 'r', encoding='utf-8') as f:
        content = f.read()

    # Replace headers
    content = re.sub(r'<th scope=""col"">\s*Sil\s*</th>\s*<th scope=""col"">\s*Güncelle\s*</th>', r'<th scope=""col"" class=""text-end"">İşlemler</th>', content)
    
    # Replace buttons
    # Pattern looks for <td>...Sil...</td> then <td>...Güncelle...</td>
    # The links might have onclick, class, etc.
    # We can match <td><a ...>Sil</a></td> \s* <td><a ...>Güncelle</a></td>
    pattern = r'<td>\s*(<a\s+href=""[^""]+""[^>]*>Sil</a>)\s*</td>\s*<td>\s*(<a\s+href=""[^""]+""[^>]*>Güncelle</a>)\s*</td>'
    replacement = r'<td class=""text-end"">\n    \1\n    \2\n</td>'
    content = re.sub(pattern, replacement, content)

    with open(path, 'w', encoding='utf-8') as f:
        f.write(content)
print('Updated files.')
