import { Component, ViewChild, ElementRef, ChangeDetectorRef } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App {
  @ViewChild('scrollMe') private myScrollContainer!: ElementRef;

  pregunta: string = '';
  cargando: boolean = false;

  categoriaSeleccionada: string = '';
  categorias: string[] = [
    '4x',
    'Deudas',
    'Liquidaciones',
    'Pagos',
    'Recibos',
    'Red Link',
    'Sistema',
    'Socios'
  ];

  historial: { texto: string; esBot: boolean }[] = [
    {
      texto: '¡Hola! Soy el asistente oficial del CAI Dolores. Elegí una categoría o escribime tu consulta directamente.',
      esBot: true
    }
  ];

  constructor(private http: HttpClient, private cdr: ChangeDetectorRef) { }

  enviarPregunta() {
    if (!this.pregunta.trim() || this.cargando) return;

    const consulta = this.pregunta.trim();

    this.historial = [
      ...this.historial,
      { texto: consulta, esBot: false }
    ];

    this.pregunta = '';
    this.cargando = true;

    this.cdr.detectChanges();
    this.scrollToBottom();

    let url = `http://localhost:5292/api/faq/ask?question=${encodeURIComponent(consulta)}`;

    if (this.categoriaSeleccionada) {
      url += `&category=${encodeURIComponent(this.categoriaSeleccionada)}`;
    }

    console.log('URL que se está llamando:', url);

    this.http.get<any>(url).subscribe({
      next: (res) => {
        console.log('Datos recibidos del backend:', res);

        const respuestaFinal =
          res && res.answer
            ? res.answer
            : 'No pude entender la respuesta.';

        this.historial = [
          ...this.historial,
          { texto: respuestaFinal, esBot: true }
        ];

        this.cargando = false;
        this.cdr.detectChanges();
        this.scrollToBottom();
      },
      error: (err) => {
        console.error('Error de red:', err);

        this.historial = [
          ...this.historial,
          { texto: 'Error de conexión con el club.', esBot: true }
        ];

        this.cargando = false;
        this.cdr.detectChanges();
        this.scrollToBottom();
      }
    });
  }

  seleccionarCategoria(categoria: string) {
    if (this.categoriaSeleccionada === categoria) return;

    this.categoriaSeleccionada = categoria;

    const mensajeBot = `Perfecto, seleccionaste la categoría ${categoria}. ¿En qué te puedo ayudar sobre ese tema?`;

    this.historial = [
      ...this.historial,
      { texto: mensajeBot, esBot: true }
    ];

    this.cdr.detectChanges();
    this.scrollToBottom();
  }

  scrollToBottom(): void {
    setTimeout(() => {
      try {
        if (this.myScrollContainer) {
          this.myScrollContainer.nativeElement.scrollTop =
            this.myScrollContainer.nativeElement.scrollHeight;
        }
      } catch (err) { }
    }, 100);
  }
}
