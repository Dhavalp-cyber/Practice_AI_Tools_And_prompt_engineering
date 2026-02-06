// Cart functionality
function updateCartBadge() {
    fetch('/Cart/GetCartCount')
        .then(response => response.json())
        .then(count => {
            const badge = document.querySelector('.cart-badge');
            if (badge) {
                badge.textContent = count;
                badge.style.display = count > 0 ? 'flex' : 'none';
            }
        });
}

// Add to cart animation
function addToCartAnimation(button) {
    const originalText = button.textContent;
    button.textContent = 'Added!';
    button.style.background = '#28a745';
    
    setTimeout(() => {
        button.textContent = originalText;
        button.style.background = '';
    }, 2000);
}

// Quantity controls
function incrementQuantity(inputId) {
    const input = document.getElementById(inputId);
    if (input) {
        input.value = parseInt(input.value) + 1;
    }
}

function decrementQuantity(inputId) {
    const input = document.getElementById(inputId);
    if (input && parseInt(input.value) > 1) {
        input.value = parseInt(input.value) - 1;
    }
}

// Image gallery for product details
function changeMainImage(imageSrc) {
    const mainImage = document.querySelector('.main-image');
    if (mainImage) {
        mainImage.src = imageSrc;
    }
    
    // Update active thumbnail
    document.querySelectorAll('.thumbnail').forEach(thumb => {
        thumb.classList.remove('active');
    });
    event.target.classList.add('active');
}

// Size and color selection
function selectOption(element, groupClass) {
    document.querySelectorAll('.' + groupClass).forEach(opt => {
        opt.classList.remove('selected');
    });
    element.classList.add('selected');
}

// Smooth scroll to top
function scrollToTop() {
    window.scrollTo({
        top: 0,
        behavior: 'smooth'
    });
}

// Price range filter
function updatePriceRange() {
    const minPrice = document.getElementById('minPrice')?.value || 0;
    const maxPrice = document.getElementById('maxPrice')?.value || 10000;
    document.getElementById('priceRangeText').textContent = `₹${minPrice} - ₹${maxPrice}`;
}

// Wishlist toggle
function toggleWishlist(button) {
    button.classList.toggle('active');
    const icon = button.querySelector('i');
    if (icon) {
        icon.classList.toggle('bi-heart');
        icon.classList.toggle('bi-heart-fill');
    }
}

// Filter sidebar toggle for mobile
function toggleFilters() {
    const sidebar = document.querySelector('.filter-sidebar');
    if (sidebar) {
        sidebar.classList.toggle('show-mobile');
    }
}

// Initialize on page load
document.addEventListener('DOMContentLoaded', function() {
    updateCartBadge();
    
    // Sticky header effect
    window.addEventListener('scroll', function() {
        const header = document.querySelector('.main-header');
        if (window.scrollY > 50) {
            header?.classList.add('scrolled');
        } else {
            header?.classList.remove('scrolled');
        }
    });
});
