<script>
    function togglePassword(id) {
            const input = document.getElementById(id);
    const icon = input.nextElementSibling;

    if (input.type === 'password') {
        input.type = 'text';
    icon.classList.remove('fa-eye');
    icon.classList.add('fa-eye-slash');
            } else {
        input.type = 'password';
    icon.classList.remove('fa-eye-slash');
    icon.classList.add('fa-eye');
            }
        }

    document.getElementById('registerForm').addEventListener('submit', function(e) {
        e.preventDefault();

    // Basic validation
    let isValid = true;
    const password = document.getElementById('password').value;
    const confirmPassword = document.getElementById('confirmPassword').value;

    if (password.length < 8) {
        isValid = false;
    showError(document.getElementById('password'));
            }

    if (password !== confirmPassword) {
        isValid = false;
    showError(document.getElementById('confirmPassword'));
            }

    if (isValid) {
        // Submit form
        this.submit();
            }
        });

    function showError(input) {
        input.classList.add('error');
    input.nextElementSibling.nextElementSibling.style.display = 'block';
            
            setTimeout(() => {
        input.classList.remove('error');
    input.nextElementSibling.nextElementSibling.style.display = 'none';
            }, 3000);
        }
</script>