const today = new Date();

// --- Рендер календаря на рік ---
function renderYear() {
    const calendar = document.getElementById('calendar');
    calendar.innerHTML = '';
    const grid = document.createElement('div');
    grid.className = 'year-grid';

    for (let i = 0; i < 12; i++) {
        const date = new Date(today.getFullYear(), i, 1);
        const box = document.createElement('div');
        box.className = 'month-box';
        box.innerHTML = `<div class="month-title">${date.toLocaleString('uk-UA', { month: 'long' })}</div>`;
        box.appendChild(generateMonthTable(date));
        grid.appendChild(box);
    }

    calendar.appendChild(grid);
}

// --- Рендер календаря на місяць ---
function renderMonth() {
    const calendar = document.getElementById('calendar');
    calendar.innerHTML = '';
    calendar.appendChild(generateMonthTable(today));
}

// --- Рендер календаря на тиждень ---
function renderWeek() {
    const calendar = document.getElementById('calendar');
    calendar.innerHTML = '';
    calendar.appendChild(generateWeekTable(today));
}

// --- Генерація таблиці місяця ---
function generateMonthTable(date) {
    const table = document.createElement('table');
    const year = date.getFullYear();
    const month = date.getMonth();
    const firstDay = new Date(year, month, 1).getDay() || 7;
    const daysInMonth = new Date(year, month + 1, 0).getDate();

    table.innerHTML = `<tr>
        <th>Пн</th><th>Вт</th><th>Ср</th><th>Чт</th>
        <th>Пт</th><th>Сб</th><th>Нд</th>
    </tr>`;

    let row = document.createElement('tr');
    for (let i = 1; i < firstDay; i++) {
        row.appendChild(document.createElement('td'));
    }

    for (let day = 1; day <= daysInMonth; day++) {
        const cell = document.createElement('td');
        cell.textContent = day;

        if (day === today.getDate() && month === today.getMonth() && year === today.getFullYear()) {
            cell.className = 'today';
        }

        // Додати клік для відкриття модального вікна візиту
        cell.addEventListener('click', () => openModal(year, month + 1, day));

        row.appendChild(cell);

        if ((row.children.length % 7) === 0) {
            table.appendChild(row);
            row = document.createElement('tr');
        }
    }

    table.appendChild(row);
    return table;
}

// --- Генерація таблиці тижня ---
function generateWeekTable(date) {
    const table = document.createElement('table');
    table.innerHTML = `<tr>
        <th>Пн</th><th>Вт</th><th>Ср</th><th>Чт</th>
        <th>Пт</th><th>Сб</th><th>Нд</th>
    </tr>`;

    const row = document.createElement('tr');
    const currentDay = date.getDay() || 7;
    const monday = new Date(date);
    monday.setDate(date.getDate() - currentDay + 1);

    for (let i = 0; i < 7; i++) {
        const day = new Date(monday);
        day.setDate(monday.getDate() + i);
        const cell = document.createElement('td');
        cell.textContent = day.getDate();

        if (day.toDateString() === today.toDateString()) {
            cell.className = 'today';
        }

        cell.addEventListener('click', () => openModal(day.getFullYear(), day.getMonth() + 1, day.getDate()));

        row.appendChild(cell);
    }

    table.appendChild(row);
    return table;
}

// --- Відкриття модального вікна для додавання візиту ---
function openModal(year, month, day) {
    const visitDate = document.getElementById('VisitDate');
    visitDate.value = `${year}-${month.toString().padStart(2, '0')}-${day.toString().padStart(2, '0')}`;
    document.getElementById('visitModal').style.display = 'flex';
}

// --- Закриття модального вікна ---
function closeModal() {
    document.getElementById('visitModal').style.display = 'none';
}

// --- Показ місяця за замовчуванням ---
renderMonth();
