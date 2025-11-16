/* Custom CSS for Auto Scaling Tester */
:root {
    --primary - color: #4e73df;
    --secondary - color: #858796;
    --success - color: #1cc88a;
    --info - color: #36b9cc;
    --warning - color: #f6c23e;
    --danger - color: #e74a3b;
    --light - color: #f8f9fc;
    --dark - color: #5a5c69;
}

body {
    background - color: var(--light - color);
    color: #333;
    font - family: 'Nunito', -apple - system, BlinkMacSystemFont, 'Segoe UI', Roboto, 'Helvetica Neue', Arial, sans - serif;
}

/* Navbar customization */
.navbar - brand {
    font - weight: 700;
    font - size: 1.25rem;
}

.navbar - dark.navbar - nav.nav - link {
    color: rgba(255, 255, 255, 0.85);
    transition: all 0.3s;
}

.navbar - dark.navbar - nav.nav - link:hover {
    color: white;
    transform: translateY(-2px);
}

/* Card styling */
.card {
    border: none;
    border - radius: 0.35rem;
    box - shadow: 0 0.15rem 1.75rem 0 rgba(58, 59, 69, 0.15);
    transition: transform 0.3s, box - shadow 0.3s;
}

.card:hover {
    transform: translateY(-5px);
    box - shadow: 0 0.5rem 2rem 0 rgba(58, 59, 69, 0.2);
}

.card - header {
    font - weight: 600;
    border - bottom: 1px solid rgba(0, 0, 0, 0.05);
}

/* Button enhancements */
.btn {
    border - radius: 0.3rem;
    padding: 0.5rem 1.25rem;
    font - weight: 600;
    transition: all 0.3s;
}

.btn - primary {
    background - color: var(--primary - color);
    border - color: var(--primary - color);
}

.btn - primary:hover {
    background - color: #2e59d9;
    border - color: #2653d4;
    transform: translateY(-2px);
}

/* Table styling */
.table {
    border - radius: 0.35rem;
    overflow: hidden;
}

.table thead th {
    background - color: var(--primary - color);
    color: white;
    border: none;
}

/* Chart container */
.chart - container {
    background - color: white;
    border - radius: 0.35rem;
    padding: 1.5rem;
    box - shadow: 0 0.15rem 1.75rem 0 rgba(58, 59, 69, 0.1);
}

/* Badge styling */
.badge {
    font - weight: 500;
    padding: 0.35em 0.65em;
}

/* Responsive adjustments */
@media(max - width: 768px) {
    .card {
        margin - bottom: 1.5rem;
    }
    
    .navbar - brand {
        font - size: 1rem;
    }
}

/* Animation for scaling actions */
@keyframes pulse {
    0 % { transform: scale(1); }
    50 % { transform: scale(1.05); }
    100 % { transform: scale(1); }
}

.scaling - action {
    animation: pulse 1s ease -in -out;
}

/* Custom tooltip styling */
.tooltip - inner {
    background - color: var(--dark - color);
    font - size: 0.85rem;
}