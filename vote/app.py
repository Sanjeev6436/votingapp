from flask import Flask, request, render_template, redirect
import redis

app = Flask(__name__)
r = redis.Redis(host='redis', port=6379)

@app.route('/', methods=['GET', 'POST'])
def index():
    if request.method == 'POST':
        option = request.form['vote']
        r.rpush('votes', option)
        return redirect('/')
    return render_template('index.html')

if __name__ == "__main__":
    app.run(host="0.0.0.0", port=80)
