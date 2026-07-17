const express = require('express');
const { Pool } = require('pg');
const app = express();

const pool = new Pool({
  host: 'postgres',
  user: 'postgres',
  password: 'postgres',
  database: 'votes'
});

app.set('view engine', 'ejs');

app.get('/', async (req, res) => {
  const result = await pool.query('SELECT option, count FROM results');
  res.render('index', { results: result.rows });
});

app.listen(80, () => console.log('Result app running on port 80'));
