window.addEventListener('load', function () {
    const topbar = document.querySelector('.topbar-wrapper');
    if (topbar) {
        topbar.innerHTML = `
      <div class="topbar">
        <div style="display:flex;align-items:center;">
          <img src="/swagger-ui/logo.png" alt="FormaTemp Logo">
          <a href="#"><span>FormaTemp API Portal</span></a>
        </div>
        <div style="color:#fff;font-weight:500;">
          <a href="https://www.forma.temp.it" target="_blank" style="color:#fff;text-decoration:none;">Visita il sito</a>
        </div>
      </div>`;
    }

    const footer = document.createElement('div');
    footer.classList.add('footer');
    footer.innerHTML = `© ${new Date().getFullYear()} FormaTemp - API Management Portal`;
    document.body.appendChild(footer);
});
