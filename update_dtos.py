import os
import re

directories = [
    r'c:\Users\User\Desktop\Real_Estate-main\RealEstate_Dapper_Api\Dtos\ProductDtos',
    r'c:\Users\User\Desktop\Real_Estate-main\RealEstate_Dapper_UI\Dtos\ProductDtos'
]

new_props = '''
        public DateTime CreatedDate { get; set; }
        public bool IsApproved { get; set; }
        public int? AppUserId { get; set; }
'''

for directory in directories:
    for filename in os.listdir(directory):
        if filename.endswith(".cs"):
            path = os.path.join(directory, filename)
            with open(path, 'r', encoding='utf-8-sig') as f:
                content = f.read()
            
            # Replace the last } (which is class end) before namespace end
            # Usually it's     }\n} or     }\r\n}
            if "CreatedDate" not in content:
                content = re.sub(r'\s*\}\s*\}\s*$', new_props + '\n    }\n}\n', content)
                with open(path, 'w', encoding='utf-8-sig') as f:
                    f.write(content)
print('Product DTOs updated properly')
