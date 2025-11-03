// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.
<script>
    function toggleReviews() {
    const reviews = document.getElementById('reviewsContainer');
    const button = document.querySelector('.more-reviews-btn');

    if (!reviews.classList.contains('show')) {
        reviews.classList.add('show');
    button.textContent = 'Сховати відгуки';
    } else {
        reviews.classList.remove('show');
    button.textContent = 'Прочитати всі відгуки';
    }
}
</script>
